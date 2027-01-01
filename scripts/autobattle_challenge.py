#!/usr/bin/env python3
"""自动战斗连续挑战回环脚本。

默认用 test_61 的完整存档副本启动一个隔离的真实 StarTrack.Server，然后以客户端协议
（RC4 + titan 帧 + RPC buckets）驱动真实服务端连续挑战活动关卡：
Execute -> 229 -> 117 -> 201 -> 114 -> 218 -> 109 -> 211 -> 111 -> ... -> 226/202 -> 107。
多波次关卡在 202 后按客户端行为发送 107，等 209 + 229 再发 117 进入下一波。

检测卡死：任一状态超过 --hang-timeout 没有预期进展、单波次回合数超过 --max-turns、
波次交接缺少 229、Execute 被拒、胜利却空奖励、战斗帧乱序等都会记录并输出现场。
"""

from __future__ import annotations

import argparse
import json
import os
import re
import shutil
import socket
import sqlite3
import subprocess
import sys
import threading
import time
import urllib.request
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
RC4_KEY_C2S = b"\xde\x31\xb5\x19\x7a\xf8\x04\x2c"
RC4_KEY_S2C = b"\x5a\xb8\x62\xfc\x15\x09\x7d\x3e"

BATTLE_CMD = {
    "Attack": 101, "Retreat": 102, "Spell": 103, "Move": 104, "Wait": 105,
    "Use": 106, "EndReward": 107, "SBreak": 108, "StartTurn": 109, "Continue": 110,
    "RequestAction": 111, "SkillPolling": 113, "OpeningSkill": 114,
    "RolesHpRecord": 115, "ResetCheckpoint": 116, "StartBattle": 117, "RaidResume": 118,
}
S2C_BATTLE = {
    201: "StartBattle", 202: "EndBattle", 203: "Attack", 204: "Retreat", 205: "Spell",
    206: "Move", 207: "Wait", 208: "Use", 209: "EndReward", 210: "SBreak",
    211: "StartTurn", 212: "Continue", 213: "RoleStatusFlag", 214: "Resume",
    215: "Retarget", 216: "Roles", 217: "SingleRetreat", 218: "OpeningSkill",
    219: "SkillTarryChange", 220: "SpellingTarryChange", 221: "RetreatRateChange",
    222: "Change", 223: "ItemRange", 224: "AttrUpdate", 225: "SkillPolling",
    226: "EndTurn", 227: "TotalDamage", 228: "ResetCheckpoint", 229: "ShowLoading",
    230: "RequestAction", 9999: "Error",
}


def configure_stdout() -> None:
    for stream in (sys.stdout, sys.stderr):
        try:
            stream.reconfigure(encoding="utf-8", errors="replace")
        except Exception:
            pass


def load_channels() -> tuple[dict[str, int], dict[str, int]]:
    text = (ROOT / "src/server/src/StarTrack.Server/RpcChannels.cs").read_text(encoding="utf-8")
    c2s: dict[str, int] = {}
    s2c: dict[str, int] = {}
    for side, name, value in re.findall(r"public const int (C2S|S2C)_(\w+) = (-?\d+);", text):
        (c2s if side == "C2S" else s2c)[name] = int(value)
    return c2s, s2c


C2S, S2C = load_channels()
S2C_NAME = {value: key for key, value in S2C.items()}
C2S_NAME = {value: key for key, value in C2S.items()}


# ---- wire format (mirrors StarTrack.Proto) ----

def varint(value: int) -> bytes:
    value &= (1 << 64) - 1
    out = bytearray()
    while value >= 0x80:
        out.append((value & 0x7F) | 0x80)
        value >>= 7
    out.append(value)
    return bytes(out)


def zigzag(value: int) -> int:
    return ((value << 1) ^ (value >> 63)) & ((1 << 64) - 1)


def f_varint(field: int, value: int) -> bytes:
    return varint(field << 3) + varint(value)


def f_bytes(field: int, data: bytes | str) -> bytes:
    if isinstance(data, str):
        data = data.encode("utf-8")
    return varint((field << 3) | 2) + varint(len(data)) + data


def encode_bucket(values: list, kind: int) -> bytes:
    out = bytearray()
    for item in values:
        if kind in (11, 12):
            out += f_varint(1, item & ((1 << 64) - 1))
        elif kind == 14:
            out += f_bytes(1, item if isinstance(item, (bytes, bytearray)) else str(item).encode("utf-8"))
        elif kind == 15:
            out += f_varint(1, zigzag(item))
    return bytes(out)


def encode_rpc(index: int, uint32=None, uint64=None, sint32=None, strings=None) -> bytes:
    out = bytearray(f_varint(1, zigzag(index)))
    for values, kind in ((uint32, 11), (uint64, 12), (sint32, 15), (strings, 14)):
        for bucket in values or []:
            out += f_bytes(kind, encode_bucket(bucket, kind))
    return bytes(out)


def encode_client_message(rpc: bytes | None = None, login: dict | None = None) -> bytes:
    out = bytearray()
    if login is not None:
        inner = f_bytes(1, login["username"])
        inner += f_bytes(2, login["password"].encode("utf-8"))
        inner += f_bytes(3, login.get("json", "{}"))
        out += f_bytes(11, inner)
    if rpc is not None:
        out += f_bytes(31, rpc)
    return bytes(out)


def read_varint(buf: bytes, pos: int) -> tuple[int, int]:
    value = 0
    shift = 0
    while True:
        byte = buf[pos]
        pos += 1
        value |= (byte & 0x7F) << shift
        if byte < 0x80:
            return value, pos
        shift += 7
        if shift > 63:
            raise ValueError("varint overflow")


def parse_fields(buf: bytes):
    pos = 0
    while pos < len(buf):
        tag, pos = read_varint(buf, pos)
        field, wire = tag >> 3, tag & 7
        if wire == 0:
            value, pos = read_varint(buf, pos)
        elif wire == 1:
            value = buf[pos:pos + 8]
            pos += 8
        elif wire == 2:
            length, pos = read_varint(buf, pos)
            value = buf[pos:pos + length]
            pos += length
        elif wire == 5:
            value = buf[pos:pos + 4]
            pos += 4
        else:
            raise ValueError(f"unsupported wire type {wire}")
        yield field, wire, value


def to_s32(value: int) -> int:
    value &= 0xFFFFFFFF
    return value - (1 << 32) if value & 0x80000000 else value


def decode_rpc(buf: bytes) -> dict:
    rpc = {
        "index": 0, "uid": None, "uint32": [], "uint64": [],
        "sint32": [], "double": [], "string": [],
    }
    bucket_keys = {11: "uint32", 12: "uint64", 13: "double", 14: "string", 15: "sint32"}
    for field, _, value in parse_fields(buf):
        if field == 1:
            rpc["index"] = to_s32((value >> 1) ^ (-(value & 1)))
        elif field == 2:
            rpc["uid"] = value
        elif field in bucket_keys:
            items = []
            for ef, _, ev in parse_fields(value):
                if ef != 1:
                    continue
                if field in (11, 12):
                    items.append(ev)
                elif field == 13:
                    import struct
                    items.append(struct.unpack("<d", ev)[0])
                elif field == 14:
                    items.append(ev)
                elif field == 15:
                    items.append(to_s32((ev >> 1) ^ (-(ev & 1))))
            rpc[bucket_keys[field]].append(items)
    return rpc


def decode_client_message(buf: bytes) -> dict:
    out = {"cmd": 0, "login": None, "login_reply": None, "rpc": []}
    for field, _, value in parse_fields(buf):
        if field == 1:
            out["cmd"] = value
        elif field == 11:
            login = {}
            for ef, _, ev in parse_fields(value):
                if ef == 1:
                    login["username"] = ev.decode("utf-8", "replace")
                elif ef == 2:
                    login["password"] = ev
                elif ef == 3:
                    login["json"] = ev.decode("utf-8", "replace")
            out["login"] = login
        elif field == 12:
            reply = {"success": False, "errno": 0}
            for ef, _, ev in parse_fields(value):
                if ef == 1:
                    reply["success"] = ev != 0
                elif ef == 2:
                    reply["errno"] = ev
            out["login_reply"] = reply
        elif field == 31:
            out["rpc"].append(decode_rpc(value))
    return out


class Rc4:
    def __init__(self, key: bytes):
        self.s = list(range(256))
        j = 0
        for n in range(256):
            j = (j + self.s[n] + key[n % len(key)]) & 0xFF
            self.s[n], self.s[j] = self.s[j], self.s[n]
        self.i = 0
        self.j = 0

    def crypt(self, data: bytes) -> bytes:
        out = bytearray(data)
        s = self.s
        i, j = self.i, self.j
        for n in range(len(out)):
            i = (i + 1) & 0xFF
            j = (j + s[i]) & 0xFF
            s[i], s[j] = s[j], s[i]
            out[n] ^= s[(s[i] + s[j]) & 0xFF]
        self.i, self.j = i, j
        return bytes(out)


def encode_frame(rc4: Rc4, message_type: int, body: bytes) -> bytes:
    size = len(body)
    checksum = ((((message_type * 3) + size) % 30) ^ 92) & 0xFF
    header = bytes([
        checksum, message_type,
        (size >> 24) & 0xFF, (size >> 16) & 0xFF, (size >> 8) & 0xFF, size & 0xFF,
    ])
    return rc4.crypt(header + body)


class ProtocolClient:
    """Wire-level client matching TitanStack's frame/RC4/RPC bucket layout."""

    def __init__(self, host: str, port: int):
        self.sock = socket.create_connection((host, port), timeout=10)
        self.sock.settimeout(0.05)
        self._send_rc4 = Rc4(RC4_KEY_C2S)
        self._send_lock = threading.Lock()
        self._frames: list[tuple[float, dict]] = []
        self._frames_lock = threading.Lock()
        self._closed = threading.Event()
        self._error: str | None = None
        self._thread = threading.Thread(target=self._reader, daemon=True)
        self._thread.start()

    def _reader(self) -> None:
        rc4 = Rc4(RC4_KEY_S2C)
        buf = bytearray()
        while not self._closed.is_set():
            try:
                data = self.sock.recv(65536)
            except socket.timeout:
                continue
            except OSError as exc:
                if not self._closed.is_set():
                    self._error = f"socket recv: {exc}"
                break
            if not data:
                if not self._closed.is_set():
                    self._error = "server closed connection"
                break
            buf += rc4.crypt(data)
            while len(buf) >= 6:
                stored, mtype = buf[0], buf[1]
                size = (buf[2] << 24) | (buf[3] << 16) | (buf[4] << 8) | buf[5]
                checksum = (((mtype * 3) + size) % 30) ^ 92
                if checksum != stored:
                    self._error = f"bad frame checksum type={mtype} size={size} stored={stored} want={checksum}"
                    self._closed.set()
                    return
                if len(buf) < 6 + size:
                    break
                body = bytes(buf[6:6 + size])
                del buf[:6 + size]
                try:
                    msg = decode_client_message(body)
                except Exception as exc:
                    self._error = f"decode frame: {exc}"
                    self._closed.set()
                    return
                with self._frames_lock:
                    self._frames.append((time.time(), msg))

    @property
    def error(self) -> str | None:
        return self._error

    @property
    def closed(self) -> bool:
        return self._closed.is_set()

    def send_frame(self, message_type: int, body: bytes) -> None:
        frame = encode_frame(self._send_rc4, message_type, body)
        with self._send_lock:
            self.sock.sendall(frame)

    def send_login(self, username: str, password: str) -> None:
        json_data = json.dumps({
            "mobile_os_type": 0, "device_id": "autobattle-loop",
            "sdk_version": "1.2.8", "client_version": "1.2.8",
            "sdk_type": 1, "sdk_uo_channel": "",
        }, separators=(",", ":"))
        body = encode_client_message(login={
            "username": username, "password": password, "json": json_data,
        })
        self.send_frame(121, body)

    def send_rpc(self, channel: str, *, uint32=None, uint64=None, sint32=None, strings=None) -> None:
        rpc = encode_rpc(C2S[channel], uint32=uint32, uint64=uint64, sint32=sint32, strings=strings)
        self.send_frame(131, encode_client_message(rpc=rpc))

    def send_training(self, cmd: int, args: list[int] | None = None, op_id: int = 0) -> None:
        uint32 = [[cmd], args or []]
        self.send_rpc("PlayerTrainingEvent", uint32=uint32, uint64=[[op_id]])

    def send_battle(self, cmd: int, sint: list[int] | None = None, strings: list[str] | None = None) -> None:
        self.send_rpc(
            "PlayerBattle",
            uint32=[[cmd]],
            sint32=[[int(x) for x in (sint or [])]],
            strings=[[s.encode("utf-8") for s in (strings or [])]],
        )

    def take_frames(self) -> list[tuple[float, dict]]:
        with self._frames_lock:
            out = self._frames[:]
            self._frames.clear()
        return out

    def close(self) -> None:
        self._closed.set()
        try:
            self.sock.close()
        except OSError:
            pass


# ---- server fixture ----

def free_port() -> int:
    with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as sock:
        sock.bind(("127.0.0.1", 0))
        return sock.getsockname()[1]


def find_dotnet(explicit: str | None) -> str:
    candidates = [explicit] if explicit else []
    candidates += [
        os.environ.get("DOTNET_EXE"),
        r"D:\dotnet\dotnet.exe",
        shutil.which("dotnet"),
        r"C:\Program Files\dotnet\dotnet.exe",
    ]
    for candidate in candidates:
        if candidate and Path(candidate).exists():
            return str(candidate)
    raise SystemExit("找不到 dotnet：用 --dotnet 指定，例如 D:\\dotnet\\dotnet.exe")


def find_source_db(explicit: str | None, account: str) -> Path:
    if explicit:
        path = Path(explicit)
        if not path.is_absolute():
            path = ROOT / path
        if not path.exists():
            raise SystemExit(f"存档库不存在：{path}")
        return path
    candidates = [
        ROOT / "work/transfer/online-startrack.db",
        ROOT / "work/dbg/live/startrack.db",
        ROOT / "work/transfer/offline-with-test61.db",
    ]
    for path in candidates:
        if not path.exists():
            continue
        try:
            with sqlite3.connect(path) as db:
                row = db.execute("SELECT 1 FROM save_player WHERE account = ? LIMIT 1", (account,)).fetchone()
            if row:
                return path
        except sqlite3.Error:
            continue
    raise SystemExit(
        f"找不到包含账号 {account} 的存档库：请用 --db 指定，"
        "例如 work/transfer/online-startrack.db"
    )


def prepare_fixture_db(source: Path, target: Path, account: str, ap: int) -> None:
    target.parent.mkdir(parents=True, exist_ok=True)
    for suffix in ("", "-wal", "-shm", "-journal"):
        Path(str(target) + suffix).unlink(missing_ok=True)
    src = sqlite3.connect(source)
    dst = sqlite3.connect(target)
    try:
        src.backup(dst)
    finally:
        dst.close()
        src.close()
    with sqlite3.connect(target) as db:
        db.execute("DELETE FROM save_credential WHERE account = ?", (account,))
        db.execute("UPDATE save_player SET action_ap = ? WHERE account = ?", (ap, account))
        try:
            db.execute("DELETE FROM save_battle WHERE account = ?", (account,))
        except sqlite3.Error:
            pass
        db.commit()


class TestServer:
    def __init__(self, args, work_dir: Path, db_path: Path):
        self.args = args
        self.work_dir = work_dir
        self.db_path = db_path
        self.http_port = args.http_port or free_port()
        self.gate_port = args.gate_port or free_port()
        self.dotnet = find_dotnet(args.dotnet)
        self.dll = self._server_dll()
        self.proc: subprocess.Popen | None = None
        self.log_path = work_dir / "server.log"
        self._log_file = None

    @staticmethod
    def _server_dll() -> Path:
        configured = os.environ.get("STARTTRACK_SERVER_DLL")
        candidates = [Path(configured)] if configured else []
        candidates.append(ROOT / "src/server/src/StarTrack.Server/bin/Release/net8.0/StarTrack.Server.dll")
        for path in candidates:
            if path.exists():
                return path
        proj = ROOT / "src/server/src/StarTrack.Server/StarTrack.Server.csproj"
        dotnet = find_dotnet(None)
        print("服务端 DLL 不存在，先构建 Release ...", flush=True)
        subprocess.run(
            [dotnet, "build", str(proj), "-c", "Release", "--no-restore", "--nologo", "-v:q"],
            cwd=ROOT, check=True,
        )
        path = candidates[-1]
        if not path.exists():
            raise SystemExit(f"构建后仍找不到服务端 DLL：{path}")
        return path

    def start(self) -> None:
        content_root = ROOT / "src/server/src/StarTrack.Server"
        env = os.environ.copy()
        env.update({
            "ASPNETCORE_ENVIRONMENT": "Development",
            "Server__Mode": "Development",
            "WebApi__Url": f"http://127.0.0.1:{self.http_port}",
            "Gate__Bind": "127.0.0.1",
            "Gate__Port": str(self.gate_port),
            "Saves__Provider": "sqlite",
            "Saves__Database": str(self.db_path),
        })
        self._log_file = open(self.log_path, "w", encoding="utf-8", errors="replace")
        self.proc = subprocess.Popen(
            [self.dotnet, "exec", str(self.dll)],
            cwd=content_root, env=env, stdout=self._log_file, stderr=subprocess.STDOUT,
        )
        deadline = time.time() + 45
        while time.time() < deadline:
            if self.proc.poll() is not None:
                raise SystemExit(f"服务端启动失败（exit {self.proc.returncode}），日志 {self.log_path}")
            try:
                with socket.create_connection(("127.0.0.1", self.gate_port), timeout=0.2):
                    pass
                with urllib.request.urlopen(f"http://127.0.0.1:{self.http_port}/__health", timeout=0.5) as resp:
                    if resp.status == 200:
                        return
            except OSError:
                time.sleep(0.2)
        raise SystemExit(f"等待服务端就绪超时，日志 {self.log_path}")

    def stop(self) -> None:
        if self.proc and self.proc.poll() is None:
            self.proc.terminate()
            try:
                self.proc.wait(timeout=5)
            except subprocess.TimeoutExpired:
                self.proc.kill()
        if self._log_file:
            self._log_file.close()


# ---- client-side auto battle ----

class RunResult:
    def __init__(self):
        self.status = "unknown"  # win / defeat / refused / hang / protocol / aborted
        self.reason = ""
        self.waves = 0
        self.turns = 0
        self.stage = 0
        self.phase = ""
        self.wave = 0
        self.max_wave = 0
        self.last_cmd = ""
        self.events: list[str] = []


class AutoBattleClient:
    def __init__(self, host: str, port: int, account: str, password: str,
                 ai_mode: int, delay: float, hang_timeout: float, max_turns: int,
                 verbose: bool):
        self.host = host
        self.port = port
        self.account = account
        self.password = password
        self.ai_mode = ai_mode
        self.delay = delay
        self.hang_timeout = hang_timeout
        self.max_turns = max_turns
        self.verbose = verbose
        self.client = ProtocolClient(host, port)
        self.events: list[str] = []
        self._t0 = time.time()
        self._progress_ts = time.time()

    def log(self, text: str, force: bool = False) -> None:
        stamp = time.time() - self._t0
        line = f"[{stamp:7.2f}] {text}"
        self.events.append(line)
        if force or self.verbose:
            print(line, flush=True)

    def _wait_frame(self, timeout: float) -> tuple[float, dict] | None:
        deadline = time.time() + timeout
        while time.time() < deadline:
            if self.client.error:
                return None
            frames = self.client.take_frames()
            if frames:
                ts, msg = frames[0]
                if len(frames) > 1:
                    # Put the rest back at the front before processing the next frame.
                    with self.client._frames_lock:
                        self.client._frames = frames[1:] + self.client._frames
                return ts, msg
            time.sleep(0.002)
        return None

    def _next_rpc(self, timeout: float):
        deadline = time.time() + timeout
        while time.time() < deadline:
            item = self._wait_frame(max(0.01, deadline - time.time()))
            if item is None:
                if self.client.error:
                    return None, None
                continue
            ts, msg = item
            for rpc in msg.get("rpc", []):
                return ts, rpc
        return None, None

    def login(self, timeout: float = 60.0) -> bool:
        self.client.send_login(self.account, self.password)
        deadline = time.time() + timeout
        login_ok = False
        established = False
        while time.time() < deadline:
            item = self._wait_frame(0.2)
            if item is None:
                if self.client.error:
                    break
                continue
            _, msg = item
            if msg.get("login_reply") is not None:
                reply = msg["login_reply"]
                login_ok = bool(reply["success"])
                self.log(f"LOGIN reply success={login_ok} errno={reply['errno']}")
                if not login_ok:
                    return False
            for rpc in msg.get("rpc", []):
                if rpc["index"] == S2C["PlayerSession"] and rpc["uint32"] and rpc["uint32"][0][0] == 1:
                    established = True
                    self.log("SESSION established")
            if login_ok and established:
                return True
        self.log(f"登录失败/超时：ok={login_ok} established={established} err={self.client.error}", force=True)
        return False

    def initial_sync(self) -> None:
        # Match the panel/login syncs a real client sends before pressing 挑战.
        self.client.send_training(1, op_id=0)
        self.client.send_rpc("PlayerGeneral", uint32=[[256]])
        self.client.send_rpc("PlayerEnergy", uint32=[[256]])
        self.client.send_rpc("PlayerCurrency", uint32=[[256]])
        self.client.send_rpc("PlayerExploration", uint32=[[16], []])
        time.sleep(min(0.3, max(0.05, self.delay)))
        self.client.take_frames()

    def _record_snapshot(self, run: RunResult, phase: str, wave: int, max_wave: int,
                         has_next: bool, turns: int, pending) -> None:
        run.phase = phase
        run.wave = wave
        run.max_wave = max_wave
        run.turns = turns
        run.last_cmd = f"pending={pending[0] if pending else None}"

    def run_challenge(self, stage: int, run_no: int) -> RunResult:
        c = self.client
        run = RunResult()
        run.stage = stage
        op_id = run_no * 1000 + 1
        phase = "await_execute"
        wave = 0
        max_wave = 0
        has_next = False
        wave_turns = 0
        total_turns = 0
        pending = None  # (cmd_name, due_time, arg)
        last_progress = time.time()
        expectation = "ExecuteReply"
        final_win = False
        stall_phase = ""

        self.log(f"=== 第 {run_no} 次挑战 关卡 {stage} ===", force=True)
        c.send_training(2, [stage], op_id=op_id)

        while phase not in ("done", "hang", "protocol", "refused", "defeat_done"):
            now = time.time()
            if c.error:
                phase = "protocol"
                run.reason = f"连接错误：{c.error}"
                break
            if now - last_progress > self.hang_timeout:
                stall_phase = phase
                phase = "hang"
                run.reason = (f"卡死：{self.hang_timeout:.1f}s 无预期进展（等待 {expectation}，"
                              f"当前 phase={stall_phase} 波次={wave}/{max_wave} 回合={total_turns} "
                              f"pending={pending}）")
                break
            if pending and now >= pending[1]:
                name, _, arg = pending
                pending = None
                if name == "OpeningSkill":
                    self.log("  -> 114 OpeningSkill")
                    c.send_battle(BATTLE_CMD["OpeningSkill"])
                    phase = "opening"
                    expectation = "218 OpeningSkill"
                elif name == "StartTurn":
                    self.log(f"  -> 109 StartTurn ai={arg}（自动战斗）")
                    c.send_battle(BATTLE_CMD["StartTurn"], sint=[arg])
                    phase = "waiting_211"
                    expectation = "211 StartTurn"
                elif name == "RequestAction":
                    self.log("  -> 111 RequestAction（托管出招）")
                    c.send_battle(BATTLE_CMD["RequestAction"], sint=[arg])
                    phase = "waiting_action"
                    expectation = "226/202"
                last_progress = time.time()

            item = self._wait_frame(0.01)
            if item is None:
                continue
            _, msg = item
            if msg.get("login_reply") is not None:
                continue
            for rpc in msg.get("rpc", []):
                channel = S2C_NAME.get(rpc["index"], str(rpc["index"]))
                u32, s32, strs = rpc["uint32"], rpc["sint32"], rpc["string"]
                cmd = None
                if u32 and u32[0]:
                    cmd = u32[0][0]
                elif s32 and s32[0]:
                    cmd = s32[0][0]

                if channel == "PlayerTrainingEvent":
                    if cmd == 18:
                        code = u32[1][0] if len(u32) > 1 and u32[1] else 1
                        if code == 0:
                            self.log(f"ExecuteReply id={u32[1][1] if len(u32) > 1 and len(u32[1]) > 1 else stage} ok")
                            phase = "await_229"
                            expectation = "229 ShowLoading"
                            last_progress = time.time()
                        else:
                            phase = "refused"
                            run.reason = f"服务端拒绝挑战 ExecuteReply={code}（AP 不足/结算未释放/队伍不可用）"
                            break
                    elif cmd == 21:
                        self.log("TrainingEvent 21 BattleEnd")
                    elif cmd == 17:
                        pass
                    continue
                if channel != "PlayerBattle":
                    continue
                if cmd == 229:
                    # ShowLoading: the real client switches to battle scene and immediately sends 117.
                    self.log("229 ShowLoading -> 117 StartBattle")
                    c.send_battle(BATTLE_CMD["StartBattle"])
                    phase = "loading"
                    expectation = "201 StartBattle"
                    last_progress = time.time()
                elif cmd == 201:
                    raw = ""
                    if strs and strs[0]:
                        raw = strs[0][0].decode("utf-8", "replace")
                    if raw and raw != "1":
                        try:
                            battle_input = json.loads(raw)
                        except json.JSONDecodeError as exc:
                            phase = "protocol"
                            run.reason = f"201 BattleInput JSON 解析失败：{exc}"
                            break
                        wave = int(battle_input.get("now_wave", 0))
                        max_wave = int(battle_input.get("max_wave", 0))
                        has_next = bool(battle_input.get("has_next", False))
                        wave_turns = 0
                        if wave <= 0 or max_wave <= 0:
                            phase = "protocol"
                            run.reason = f"201 波次字段异常 now_wave={wave} max_wave={max_wave}"
                            break
                        enemies = battle_input.get("mob_ids") or []
                        if not enemies:
                            enemies = [e.get("id") for e in battle_input.get("enemy_roles", [])]
                        self.log(f"201 wave={wave}/{max_wave} has_next={has_next} "
                                 f"group={battle_input.get('mob_group_id')} scene={battle_input.get('battle_scene_id')} "
                                 f"enemies={enemies}")
                        # The battle scene loads, then StartStatusState sends OpeningSkill.
                        pending = ("OpeningSkill", time.time() + self.delay, 0)
                        phase = "await_opening_send"
                        expectation = "114 OpeningSkill -> 218"
                        last_progress = time.time()
                    else:
                        # First 201 frame is the DataSegment header "1"; wait for the body.
                        pass
                elif cmd == 218:
                    if phase == "opening":
                        self.log("218 OpeningSkill")
                        pending = ("StartTurn", time.time() + self.delay, self.ai_mode)
                        phase = "ready_109"
                        expectation = "109 StartTurn -> 211"
                        last_progress = time.time()
                    else:
                        self.log(f"218 在 phase={phase} 收到（忽略）", force=False)
                elif cmd == 211:
                    if phase == "waiting_211":
                        self.log("211 StartTurn")
                        pending = ("RequestAction", time.time() + self.delay, self.ai_mode)
                        phase = "ready_111"
                        expectation = "111 RequestAction -> 226/202"
                        last_progress = time.time()
                    else:
                        run.events.append(f"UNEXPECTED 211 in phase={phase}")
                elif cmd == 226:
                    if phase == "waiting_action":
                        wave_turns += 1
                        total_turns += 1
                        self.log(f"226 EndTurn（本波第 {wave_turns} 回合，总 {total_turns}）")
                        if wave_turns > self.max_turns:
                            stall_phase = phase
                            phase = "hang"
                            run.reason = (f"疑似死循环：本波回合数超过 {self.max_turns} 仍未结束"
                                          f"（phase={stall_phase} 波次={wave}/{max_wave}）")
                            break
                        pending = ("StartTurn", time.time() + max(self.delay, 0.02), self.ai_mode)
                        phase = "ready_109"
                        expectation = "109 StartTurn -> 211"
                        last_progress = time.time()
                    else:
                        run.events.append(f"UNEXPECTED 226 in phase={phase}")
                elif cmd == 230:
                    pass
                elif cmd == 202:
                    arr = strs[0] if strs else []
                    win = bool(arr and arr[0] == b"true")
                    reward = arr[1] if len(arr) > 1 else b""
                    self.log(f"202 EndBattle win={win} reward_len={len(reward)} has_next={has_next} phase={phase}")
                    pending = None
                    if phase not in ("waiting_action", "ready_111", "ready_109", "waiting_211"):
                        run.events.append(f"UNEXPECTED 202 in phase={phase}")
                    if not win:
                        final_win = False
                        self.log("  -> 107 EndReward（战败关闭结算）")
                        c.send_battle(BATTLE_CMD["EndReward"])
                        phase = "defeat_finalizing"
                        expectation = "209 EndReward(战败)"
                        last_progress = time.time()
                        continue
                    final_win = not has_next
                    if has_next and not reward:
                        self.log("202 中间波次：空奖励，跳过结算面板 -> 107")
                        phase = "handoff"
                        expectation = "209 EndReward + 229 ShowLoading"
                    elif has_next and reward:
                        run.events.append("WARN 中间波次 202 带了奖励载荷")
                        phase = "handoff"
                        expectation = "209 EndReward + 229 ShowLoading"
                    elif not has_next and not reward:
                        run.events.append("WARN 最终波次 202 奖励载荷为空（客户端会跳过结算面板）")
                        phase = "finalizing"
                        expectation = "209 EndReward"
                    else:
                        phase = "finalizing"
                        expectation = "209 EndReward"
                    c.send_battle(BATTLE_CMD["EndReward"])
                    last_progress = time.time()
                elif cmd == 209:
                    if phase == "handoff":
                        self.log("209 EndReward（中间波次交接）")
                        expectation = "229 ShowLoading（下一波）"
                        # Wait for 229 (can arrive in the same batch).
                        last_progress = time.time()
                    elif phase == "finalizing":
                        self.log("209 EndReward（最终波次完成）")
                        if final_win:
                            phase = "done"
                            run.status = "win"
                        else:
                            phase = "defeat_done"
                            run.status = "defeat"
                    elif phase == "defeat_finalizing":
                        self.log("209 EndReward（战败收尾完成）")
                        phase = "defeat_done"
                        run.status = "defeat"
                        final_win = False
                    else:
                        run.events.append(f"UNEXPECTED 209 in phase={phase}")
                        if phase in ("loading", "opening"):
                            pass
                elif cmd == 225:
                    state = s32[0][0] if s32 and s32[0] else 0
                    if state != 4:
                        c.send_battle(BATTLE_CMD["SkillPolling"])
                elif cmd == 9999:
                    phase = "protocol"
                    run.reason = f"服务端返回战斗错误 9999 s32={s32} str={strs}"
                    break
                elif cmd in (203, 204, 205, 206, 207, 208, 210, 212, 213, 214, 215, 216, 217, 219, 220, 221, 222, 223, 224, 227, 228):
                    # Normal performance/aux frames: the client only plays them.
                    if cmd == 214:
                        run.events.append("WARN 收到 214 Resume（非预期重连恢复）")
                else:
                    run.events.append(f"UNKNOWN battle cmd={cmd}")

                if phase == "done" or phase == "defeat_done":
                    break
            if phase == "refused":
                break

        if phase == "hang":
            run.status = "hang"
            run.phase = stall_phase or run.phase
            run.reason = run.reason or "卡死"
        elif phase == "protocol":
            run.status = "protocol"
            run.phase = stall_phase or phase
            run.reason = run.reason or "协议异常"
        elif phase == "refused":
            run.status = "refused"
            run.phase = phase
        elif phase == "defeat_done":
            run.status = "defeat"
            run.phase = phase
        elif phase == "done":
            run.status = "win"
            run.phase = phase
        else:
            run.status = "hang"
            run.phase = stall_phase or phase
            run.reason = run.reason or "未完成挑战循环"
        run.waves = max_wave
        run.turns = total_turns
        run.wave = wave
        run.max_wave = max_wave
        run.last_cmd = f"expected={expectation} pending={pending} ai_mode={self.ai_mode}"
        run.events = self.events[-250:]
        # Drain the tail that arrived with 209 (sync/currency/backpack etc.) like a real client.
        time.sleep(min(0.25, max(0.05, self.delay)))
        self.client.take_frames()
        return run


def main() -> int:
    configure_stdout()
    parser = argparse.ArgumentParser(
        description="自动战斗连续挑战回环脚本（真实服务端 + 客户端协议状态机）")
    parser.add_argument("--account", default="test_61", help="测试账号，默认 test_61")
    parser.add_argument("--password", default="autobattle", help="临时副本首次登录用的密码")
    parser.add_argument("--db", default="", help="存档库（默认自动找含 test_61 的 online-startrack.db）")
    parser.add_argument("--stage", type=int, default=9007,
                        help="挑战关卡；默认 9007（连续接战 2 波次）。大乱斗可用 3011 等")
    parser.add_argument("--stages", default="", help="逗号分隔关卡列表，按顺序轮换，如 9007,9008")
    parser.add_argument("--runs", type=int, default=20, help="连续挑战次数，默认 20")
    parser.add_argument("--ai-mode", choices=["complex", "simple"], default="complex",
                        help="自动战斗模式：complex=全自动(2)，simple=半自动(1)")
    parser.add_argument("--delay", type=float, default=0.08,
                        help="模拟客户端每步处理/动画等待秒数，默认 0.08")
    parser.add_argument("--hang-timeout", type=float, default=8.0,
                        help="无预期进展判定卡死的秒数，默认 8")
    parser.add_argument("--max-turns", type=int, default=200,
                        help="单波次最大回合数，超过判疑似死循环，默认 200")
    parser.add_argument("--ap", type=int, default=99999, help="测试副本行动力，默认 99999")
    parser.add_argument("--dotnet", default="", help="dotnet.exe 路径")
    parser.add_argument("--http-port", type=int, default=0, help="隔离服务端 HTTP 端口（默认随机）")
    parser.add_argument("--gate-port", type=int, default=0, help="隔离服务端 Gate 端口（默认随机）")
    parser.add_argument("--work-dir", default="", help="日志/临时库输出目录，默认 work/autobattle")
    parser.add_argument("--keep-db", action="store_true", help="保留临时存档副本")
    parser.add_argument("--verbose", action="store_true", help="逐帧打印")
    args = parser.parse_args()

    source_db = find_source_db(args.db, args.account)
    stamp = time.strftime("%Y%m%d-%H%M%S")
    work_dir = Path(args.work_dir) if args.work_dir else (ROOT / "work/autobattle" / stamp)
    if not work_dir.is_absolute():
        work_dir = ROOT / work_dir
    work_dir.mkdir(parents=True, exist_ok=True)
    fixture = work_dir / "test.db"
    prepare_fixture_db(source_db, fixture, args.account, args.ap)
    print(f"存档库副本: {fixture}（源 {source_db}，账号 {args.account}，临时 AP={args.ap}）", flush=True)

    server = TestServer(args, work_dir, fixture)
    client = None
    started_at = time.time()
    try:
        server.start()
        print(f"隔离服务端就绪: http=127.0.0.1:{server.http_port} gate=127.0.0.1:{server.gate_port} "
              f"log={server.log_path}", flush=True)
        ai_mode = 2 if args.ai_mode == "complex" else 1
        deadline = time.time() + 35
        while time.time() < deadline:
            try:
                client = AutoBattleClient("127.0.0.1", server.gate_port, args.account,
                                          args.password, ai_mode, args.delay,
                                          args.hang_timeout, args.max_turns, args.verbose)
                break
            except OSError:
                time.sleep(0.2)
        if client is None:
            print("无法连接隔离服务端", file=sys.stderr)
            return 2
        if not client.login():
            return 2
        client.initial_sync()

        stages = [int(x) for x in args.stages.split(",") if x.strip()] if args.stages else [args.stage]
        summary = {"runs": 0, "wins": 0, "defeats": 0, "refused": 0, "hangs": 0,
                   "protocol_errors": 0, "waves": 0, "turns": 0, "started": stamp}
        failures: list[RunResult] = []
        for i in range(1, args.runs + 1):
            stage = stages[(i - 1) % len(stages)]
            result = client.run_challenge(stage, i)
            summary["runs"] += 1
            summary["waves"] += result.waves
            summary["turns"] += result.turns
            if result.status == "win":
                summary["wins"] += 1
            elif result.status == "defeat":
                summary["defeats"] += 1
            elif result.status == "refused":
                summary["refused"] += 1
            elif result.status == "hang":
                summary["hangs"] += 1
            else:
                summary["protocol_errors"] += 1
            print(f"[{i}/{args.runs}] stage={stage} status={result.status} waves={result.waves} "
                  f"turns={result.turns}" + (f" reason={result.reason}" if result.reason else ""), flush=True)
            if result.status not in ("win",):
                failures.append(result)
                failure_path = work_dir / f"failure-run{i}.txt"
                lines = [
                    f"run={i} stage={stage} status={result.status} phase={result.phase}",
                    f"wave={result.wave}/{result.max_wave} turns={result.turns}",
                    f"reason={result.reason}",
                    f"pending={result.last_cmd}",
                    "--- events ---",
                    *result.events,
                    "--- server.log tail ---",
                ]
                try:
                    tail = server.log_path.read_text(encoding="utf-8", errors="replace").splitlines()[-120:]
                    lines.extend(tail)
                except OSError:
                    pass
                failure_path.write_text("\n".join(lines), encoding="utf-8")
                print(f"失败现场已保存: {failure_path}", flush=True)
                if result.status in ("hang", "protocol"):
                    break
        summary["failed"] = len(failures)
        summary["work_dir"] = str(work_dir)
        summary["elapsed_sec"] = round(time.time() - started_at, 1)
        print("\n=== 汇总 ===")
        print(json.dumps(summary, ensure_ascii=False, indent=2))
        (work_dir / "summary.json").write_text(json.dumps(summary, ensure_ascii=False, indent=2), encoding="utf-8")
        return 0 if not failures else 1
    finally:
        if client is not None:
            client.client.close()
        server.stop()
        if not args.keep_db:
            try:
                fixture.unlink(missing_ok=True)
            except OSError:
                pass


if __name__ == "__main__":
    raise SystemExit(main())
