#!/usr/bin/env python3
"""ADB 真实 UI 自动战斗连续挑战脚本。

针对已登录的 startrack64 模拟器（默认 emulator-5554，分辨率 1280x720）：
  点击最上方关卡行 -> 战斗信息页点「挑战」-> 自动战斗（默认账号已开全自动）
  -> 结算页点「战斗结束」-> 通关弹窗点「确认」-> 回到列表继续下一关。

用模板匹配识别页面，不依赖 uiautomator（Unity 面板没有原生控件树）。
服务端日志从 logcat 读取，用来确认进入战斗、自动模式、波次数和回合数，并检测卡死。
"""

from __future__ import annotations

import argparse
import json
import re
import shutil
import subprocess
import sys
import time
from pathlib import Path

import cv2
import numpy as np

ROOT = Path(__file__).resolve().parent.parent
TPL_DIR = Path(__file__).resolve().parent / "autobattle_ui_templates"
TEMPLATES = ("panel_title", "challenge", "result_skip", "result_end", "confirm", "ok_confirm",
             "speed_normal", "speed_double", "chest_ready")
SCREEN_W, SCREEN_H = 1280, 720
STAGE_ROW_POINT = (650, 340)
CHEST_ROW_POINT = (650, 240)
SECTION_POINTS = {0: (200, 225), 1: (200, 280), 2: (200, 333)}


def configure_stdout() -> None:
    for stream in (sys.stdout, sys.stderr):
        try:
            stream.reconfigure(encoding="utf-8", errors="replace")
        except Exception:
            pass


def find_adb(explicit: str) -> str:
    candidates = [explicit, "E:/android-sdk/platform-tools/adb.exe", shutil.which("adb")]
    for candidate in candidates:
        if candidate and Path(candidate).exists():
            return str(candidate)
    raise SystemExit("找不到 adb，用 --adb 指定路径")


class UiAutomator:
    def __init__(self, args, run_dir: Path, log_file):
        self.args = args
        self.serial = args.serial
        self.adb = find_adb(args.adb)
        self.run_dir = run_dir
        self.log_file = log_file
        self.templates: dict[str, np.ndarray] = {}
        for name in TEMPLATES:
            path = TPL_DIR / f"{name}.png"
            tpl = cv2.imread(str(path), cv2.IMREAD_COLOR)
            if tpl is None:
                raise SystemExit(f"缺少界面模板：{path}")
            self.templates[name] = tpl
        self.logcat_baseline = 0
        self._check_device()

    def log(self, text: str) -> None:
        line = f"[{time.strftime('%H:%M:%S')}] {text}"
        print(line, flush=True)
        self.log_file.write(line + "\n")
        self.log_file.flush()

    def _adb(self, *args: str, timeout: float = 20.0, binary: bool = False):
        result = subprocess.run(
            [self.adb, "-s", self.serial, *args],
            capture_output=True, timeout=timeout,
        )
        if result.returncode != 0:
            err = result.stderr.decode("utf-8", "replace").strip()
            raise RuntimeError(f"adb {' '.join(args)} failed ({result.returncode}): {err}")
        return result.stdout if binary else result.stdout.decode("utf-8", "replace")

    def _check_device(self) -> None:
        devices = subprocess.run([self.adb, "devices"], capture_output=True, text=True, timeout=15).stdout
        if self.serial not in devices:
            raise SystemExit(f"设备 {self.serial} 未连接：\n{devices}")
        avd = self._adb("emu", "avd", "name", timeout=10).replace("OK", "").strip()
        if not self.args.force_serial and avd != "startrack64":
            raise SystemExit(f"拒绝操作：{self.serial} 的 AVD 是 {avd!r}，不是 startrack64（--force-serial 可跳过）")
        self.log(f"目标设备 {self.serial} / AVD {avd}")

    def tap(self, point: tuple[int, int], label: str = "") -> None:
        x, y = int(point[0]), int(point[1])
        self.log(f"点击 {label or ''} ({x},{y})".replace("  ", " "))
        self._adb("shell", f"input tap {x} {y}", timeout=10)
        time.sleep(self.args.tap_delay)

    def screenshot(self, name: str | None = None) -> np.ndarray:
        raw = self._adb("exec-out", "screencap", "-p", timeout=20, binary=True)
        img = cv2.imdecode(np.frombuffer(raw, dtype=np.uint8), cv2.IMREAD_COLOR)
        if img is None:
            raise RuntimeError("截图解码失败")
        if img.shape[1] != SCREEN_W or img.shape[0] != SCREEN_H:
            self.log(f"警告：截图分辨率 {img.shape[1]}x{img.shape[0]} 不是 {SCREEN_W}x{SCREEN_H}，模板可能失配")
        if name:
            cv2.imwrite(str(self.run_dir / name), img)
        return img

    def match(self, screen: np.ndarray, name: str) -> tuple[float, tuple[int, int]]:
        tpl = self.templates[name]
        if screen.shape[0] < tpl.shape[0] or screen.shape[1] < tpl.shape[1]:
            return 0.0, (0, 0)
        result = cv2.matchTemplate(screen, tpl, cv2.TM_CCOEFF_NORMED)
        _, score, _, loc = cv2.minMaxLoc(result)
        h, w = tpl.shape[:2]
        return float(score), (loc[0] + w // 2, loc[1] + h // 2)

    def find(self, screen: np.ndarray, name: str, threshold: float) -> tuple[int, int] | None:
        score, center = self.match(screen, name)
        return center if score >= threshold else None

    def logcat_clear(self) -> None:
        try:
            self._adb("logcat", "-c", timeout=10)
        except RuntimeError:
            pass

    def logcat_text(self) -> str:
        try:
            return self._adb("logcat", "-d", "-t", "4000", timeout=15)
        except RuntimeError:
            return ""

    def wait_for(self, name: str, threshold: float, timeout: float,
                 save_name: str | None = None) -> tuple[bool, np.ndarray | None, tuple[int, int] | None]:
        deadline = time.time() + timeout
        last_img = None
        while time.time() < deadline:
            last_img = self.screenshot()
            hit = self.find(last_img, name, threshold)
            if hit is not None:
                if save_name:
                    cv2.imwrite(str(self.run_dir / save_name), last_img)
                return True, last_img, hit
            time.sleep(self.args.poll)
        if last_img is not None:
            cv2.imwrite(str(self.run_dir / f"timeout-{name}.png"), last_img)
        return False, last_img, None

    def ensure_panel(self) -> None:
        deadline = time.time() + max(self.args.clear_timeout, 40.0)
        last_result_click = 0.0
        while time.time() < deadline:
            img = self.screenshot("current.png")
            ok = self.find(img, "ok_confirm", 0.80)
            if ok is not None:
                time.sleep(0.3)
                self.tap(ok, "确定（奖励弹窗）")
                time.sleep(1.0)
                continue
            confirm = self.find(img, "confirm", 0.78)
            if confirm is not None:
                time.sleep(0.3)
                self.tap(confirm, "通关确认（恢复）")
                time.sleep(1.0)
                continue
            if self.find(img, "panel_title", 0.80) is not None:
                return
            if self.find(img, "result_skip", 0.72) is not None or self.find(img, "result_end", 0.78) is not None:
                if time.time() - last_result_click > 2.5:
                    time.sleep(0.6)
                    self.tap((1170, 627), "战斗结束（恢复）")
                    last_result_click = time.time()
                else:
                    time.sleep(self.args.poll)
                continue
            # 加载页/切场景中：继续等，不要立刻报错。
            time.sleep(self.args.poll)
        self.screenshot("failure-ensure-panel.png")
        raise SystemExit("等待活动列表超时：当前画面不是「游击士战斗训练-活动」列表页")

    def battle_log_stats(self, text: str) -> dict:
        reqs = [(int(cmd), int(s32) if s32 else None)
                for cmd, s32 in re.findall(r"battle request (\d+)(?: s32=(-?\d+))?", text)]
        commands = [int(cmd) for cmd in re.findall(r"→ PlayerBattle cmd=(\d+)", text)]
        starts = sum(1 for cmd in commands if cmd == 117) or sum(1 for cmd, _ in reqs if cmd == 117)
        turns = sum(1 for cmd, _ in reqs if cmd == 111)
        modes = [s32 for cmd, s32 in reqs if cmd == 109 and s32 is not None]
        waves_ends = sum(1 for cmd, _ in reqs if cmd == 107)
        return {
            "starts": starts,
            "turns": turns,
            "mode": modes[-1] if modes else None,
            "wave_ends": waves_ends,
        }

    def find_chest_ready(self, screen: np.ndarray) -> tuple[int, int] | None:
        tpl = self.templates["chest_ready"]
        if screen.shape[0] < tpl.shape[0] or screen.shape[1] < tpl.shape[1]:
            return None
        result = cv2.matchTemplate(screen, tpl, cv2.TM_CCOEFF_NORMED)
        sub = result[170:660, :]
        if sub.size == 0:
            return None
        _, score, _, loc = cv2.minMaxLoc(sub)
        # 模板只截「未通关」红色角标（不依赖小节名）：可领取=1.0，已领取/锁定<=0.82。
        if float(score) < 0.93:
            return None
        h, w = tpl.shape[:2]
        badge_y = loc[1] + 170 + h // 2
        # 点宝箱行中部的文字区（x=650），红角标位置本身不是点击热区。
        return (650, badge_y + 21)

    def is_chest_ready(self, screen: np.ndarray) -> bool:
        return self.find_chest_ready(screen) is not None

    def scroll_list_top(self) -> None:
        try:
            self._adb("shell", "input swipe 700 300 700 520 400", timeout=10)
        except Exception:
            pass
        # 等滚动惯性停稳，避免随后的点击被当成「停止滚动」吞掉。
        time.sleep(1.0)

    def claim_chest(self, index: int) -> None:
        self.log("检测到可领取的章节通关宝箱，先领取")
        confirm_img = None
        for attempt in range(1, 4):
            point = self.find_chest_ready(self.screenshot()) or CHEST_ROW_POINT
            self.tap(point, "章节通关宝箱" + (f"（第{attempt}次）" if attempt > 1 else ""))
            deadline = time.time() + 8
            while time.time() < deadline:
                img = self.screenshot()
                confirm = self.find(img, "confirm", 0.78) or self.find(img, "ok_confirm", 0.80)
                if confirm is not None:
                    confirm_img = (img, confirm)
                    break
                if self.find(img, "panel_title", 0.82) is not None and not self.is_chest_ready(img):
                    break
                time.sleep(self.args.poll)
            if confirm_img is not None:
                break
        if confirm_img is None:
            # 可能点击未生效或宝箱已领取；交给调用方重新截图判断
            if self.is_chest_ready(self.screenshot()):
                raise RuntimeError("章节通关宝箱点击后未出现确认弹窗")
            return
        img, _ = confirm_img
        cv2.imwrite(str(self.run_dir / f"chest-{index}.png"), img)
        clear_deadline = time.time() + 20
        last_click = 0.0
        while time.time() < clear_deadline:
            img = self.screenshot()
            confirm = self.find(img, "confirm", 0.78) or self.find(img, "ok_confirm", 0.80)
            if confirm is None and self.find(img, "panel_title", 0.82) is not None:
                self.log("章节通关宝箱已领取")
                time.sleep(0.8)
                return
            if confirm is not None and time.time() - last_click >= 1.6:
                time.sleep(0.4)
                self.tap(confirm, "宝箱确认")
                last_click = time.time()
            else:
                time.sleep(self.args.poll)
        raise RuntimeError("章节通关宝箱确认弹窗未能关闭")

    def select_section(self, section: int) -> None:
        self.ensure_panel()
        self.tap(SECTION_POINTS[section], f"连续接战小节 {section}")
        time.sleep(1.2)
        self.ensure_panel()

    def open_activity(self) -> None:
        img = self.screenshot()
        if self.find(img, "panel_title", 0.80) is not None:
            return
        self.tap((1058, 360), "城市-探索")
        time.sleep(2.0)
        self.tap((1130, 270), "快捷栏-挑战")
        time.sleep(2.0)
        self.tap((888, 100), "游击士战斗训练-活动")
        time.sleep(2.0)
        self.ensure_panel()

    def run_battle(self, index: int) -> dict:
        self.log(f"=== 第 {index} 次挑战开始 ===")
        for _ in range(30):
            self.ensure_panel()
            self.scroll_list_top()
            img = self.screenshot()
            if self.is_chest_ready(img):
                self.claim_chest(index)
                continue
            break
        else:
            raise RuntimeError("连续多次检测到章节宝箱但没有推进")
        self.ensure_panel()
        ok = False
        challenge_btn = None
        for attempt in range(1, 4):
            self.scroll_list_top()
            self.tap(STAGE_ROW_POINT, "关卡列表最上方关卡" + (f"（第{attempt}次）" if attempt > 1 else ""))
            ok, screen, challenge_btn = self.wait_for("challenge", 0.80, 4, f"run{index}-info.png")
            if ok:
                break
            self.ensure_panel()
        if not ok:
            raise RuntimeError("点击关卡后未进入战斗信息页（找不到「挑战」按钮）")
        self.logcat_clear()
        self.tap(challenge_btn, "挑战")

        # 1) 等待客户端发出 117 StartBattle（说明 Execute/ShowLoading/切入战斗完成）
        start_deadline = time.time() + self.args.enter_timeout
        entered = False
        last_progress_log = time.time()
        toggled_auto = 0
        auto_logged = False
        while time.time() < start_deadline:
            text = self.logcat_text()
            stats = self.battle_log_stats(text)
            if stats["starts"] > 0:
                entered = True
                break
            if not auto_logged and re.search(r"PlayerTrainingEvent cmd=2", text):
                self.log("服务端已收到 Execute，等待 117 StartBattle")
                auto_logged = True
            time.sleep(0.35)
        if not entered:
            img = self.screenshot(f"failure-run{index}-no-battle.png")
            self.logcat(f"failure-run{index}-no-battle.logcat")
            raise RuntimeError(f"点挑战后 {self.args.enter_timeout}s 内未进入战斗（没有 117 StartBattle）")
        self.log("已进入战斗（117 StartBattle），等待自动战斗结算 ...")

        # 1.5) 确认战斗加速处于 2x：正常速度图标点一次切到 Speed up（Double），已加速则不动。
        speed_deadline = time.time() + 12
        while time.time() < speed_deadline:
            img = self.screenshot()
            if self.find(img, "speed_double", 0.80) is not None:
                self.log("战斗加速已开启：Speed up (2x)")
                break
            if self.find(img, "speed_normal", 0.80) is not None:
                self.tap((1168, 256), "Speed up（切换 2x 战斗加速）")
                self.log("已切换战斗加速：Speed up (2x)")
                break
            time.sleep(0.5)

        # 2) 轮询截图直到出现「战斗结算」；同时用 logcat 统计波次/回合/自动模式
        battle_deadline = time.time() + self.args.battle_timeout
        result_img = None
        last_stats = {"starts": 0, "turns": 0, "mode": None, "wave_ends": 0}
        while time.time() < battle_deadline:
            text = self.logcat_text()
            stats = self.battle_log_stats(text)
            last_stats = stats
            mode = stats["mode"]
            if mode is not None and not auto_logged:
                auto_logged = True
                self.log(f"服务端确认自动战斗模式：109 s32={mode}（2=全自动）")
                if mode != 2 and toggled_auto < 2:
                    # 账号若之前是手动/半自动，点右上角「自动」切到全自动。
                    toggled_auto += 1
                    self.tap((1190, 48), "右上角自动战斗切换")
            img = self.screenshot()
            if self.find(img, "result_skip", 0.72) is not None or self.find(img, "result_end", 0.78) is not None:
                result_img = img
                cv2.imwrite(str(self.run_dir / f"run{index}-result.png"), img)
                break
            if time.time() - last_progress_log >= 10:
                last_progress_log = time.time()
                self.log(f"自动战斗进行中：已开波次={stats['starts']} 回合={stats['turns']} "
                         f"波次结算={stats['wave_ends']} 模式={mode}")
            time.sleep(self.args.poll)
        if result_img is None:
            self.screenshot(f"failure-run{index}-hang.png")
            self.logcat(f"failure-run{index}-hang.logcat")
            raise RuntimeError(
                f"卡死/超时：{self.args.battle_timeout}s 内没有出现战斗结算页 "
                f"(波次={last_stats['starts']} 回合={last_stats['turns']} 模式={last_stats['mode']})"
            )
        # 最终统计一次完整 logcat
        text = self.logcat_text()
        stats = self.battle_log_stats(text)
        self.log(f"战斗结算出现：波次={stats['starts']} 回合={stats['turns']} 自动模式={stats['mode']}")

        # 3) 点「战斗结束」；结算页入场动画未结束时点击可能不生效，所以隔一会儿确认并补点。
        time.sleep(0.8)
        for attempt in range(1, 4):
            img = self.screenshot()
            if self.find(img, "result_skip", 0.72) is None and self.find(img, "result_end", 0.78) is None:
                break
            end_btn = self.find(img, "result_end", 0.78) or (1170, 627)
            self.tap(end_btn, "战斗结束" + (f"（第{attempt}次）" if attempt > 1 else ""))
            time.sleep(1.2)
        self.log("已点战斗结束，等待返回列表/通关弹窗 ...")

        # 4) 等加载完出现「战斗训练通过」弹窗的「确认」按钮；弹窗入场动画期间的点击可能不生效，具备补点。
        clear_deadline = time.time() + self.args.clear_timeout
        handled = False
        last_confirm_click = 0.0
        saved_clear = False
        while time.time() < clear_deadline:
            img = self.screenshot()
            if self.find(img, "panel_title", 0.82) is not None and self.find(img, "confirm", 0.78) is None:
                handled = True
                break
            confirm = self.find(img, "confirm", 0.78)
            if confirm is not None:
                if not saved_clear:
                    cv2.imwrite(str(self.run_dir / f"run{index}-clear.png"), img)
                    saved_clear = True
                if time.time() - last_confirm_click >= 1.6:
                    time.sleep(0.4)
                    self.tap(confirm, "通关确认")
                    last_confirm_click = time.time()
                else:
                    time.sleep(self.args.poll)
                continue
            time.sleep(self.args.poll)
        if not handled:
            self.screenshot(f"failure-run{index}-clear-timeout.png")
            self.logcat(f"failure-run{index}-clear-timeout.logcat")
            raise RuntimeError("结算后既没有点掉通关确认弹窗，也没有回到活动列表")
        cv2.imwrite(str(self.run_dir / f"run{index}-panel.png"), img)
        time.sleep(0.6)
        return {
            "waves": max(1, stats["starts"]),
            "turns": stats["turns"],
            "mode": stats["mode"],
            "wave_ends": stats["wave_ends"],
            "status": "win",
        }

    def logcat(self, filename: str) -> None:
        try:
            text = self.logcat_text()
            (self.run_dir / filename).write_text(text, encoding="utf-8", errors="replace")
        except Exception:
            pass


def main() -> int:
    configure_stdout()
    parser = argparse.ArgumentParser(description="ADB 真实 UI 自动战斗连续挑战")
    parser.add_argument("--serial", default="emulator-5554", help="模拟器序列号，默认 emulator-5554")
    parser.add_argument("--force-serial", action="store_true", help="允许非 startrack64 的 AVD")
    parser.add_argument("--adb", default="", help="adb 路径")
    parser.add_argument("--runs", type=int, default=5, help="连续挑战次数，默认 5")
    parser.add_argument("--poll", type=float, default=1.0, help="轮询截图间隔秒数，默认 1")
    parser.add_argument("--tap-delay", type=float, default=0.4, help="每次点击后等待秒数，默认 0.4")
    parser.add_argument("--enter-timeout", type=float, default=45.0, help="点挑战后进入战斗超时，默认 45s")
    parser.add_argument("--battle-timeout", type=float, default=240.0, help="单场战斗结算超时，默认 240s")
    parser.add_argument("--clear-timeout", type=float, default=45.0, help="战斗结束后回到列表超时，默认 45s")
    parser.add_argument("--work-dir", default="", help="截图/日志目录，默认 work/ui-auto/run-<时间>")
    parser.add_argument("--sections", default="", help="按小节连续战斗计划，如 0:40,1:48,2:30（小节:场数）")
    parser.add_argument("--auto-open", action="store_true", help="自动从城市进入 活动→连续接战 列表")
    args = parser.parse_args()

    stamp = time.strftime("%Y%m%d-%H%M%S")
    run_dir = Path(args.work_dir) if args.work_dir else (ROOT / "work/ui-auto" / f"run-{stamp}")
    if not run_dir.is_absolute():
        run_dir = ROOT / run_dir
    run_dir.mkdir(parents=True, exist_ok=True)
    if args.sections:
        plan = []
        for part in args.sections.split(","):
            sec, cnt = part.split(":")
            plan.append((int(sec), int(cnt)))
    else:
        plan = [(None, args.runs)]
    total_battles = sum(cnt for _, cnt in plan)
    started = time.time()
    summary = {"runs_requested": total_battles, "completed": 0, "waves": 0, "turns": 0,
               "failed": 0, "work_dir": str(run_dir), "started": stamp,
               "plan": [{"section": s, "battles": c} for s, c in plan]}
    completed_total = 0
    with open(run_dir / "ui-auto.log", "w", encoding="utf-8") as log_file:
        try:
            ui = UiAutomator(args, run_dir, log_file)
            if args.auto_open:
                ui.open_activity()
            stop = False
            for section, count in plan:
                if stop:
                    break
                if section is not None:
                    ui.select_section(section)
                done_section = 0
                while done_section < count:
                    completed_total += 1
                    try:
                        result = ui.run_battle(completed_total)
                    except Exception as exc:
                        summary["failed"] += 1
                        ui.log(f"失败：{exc}")
                        stop = True
                        break
                    done_section += 1
                    summary["completed"] += 1
                    summary["waves"] += result["waves"]
                    summary["turns"] += result["turns"]
                    summary["elapsed_sec"] = round(time.time() - started, 1)
                    ui.log(f"[总 {completed_total}/{total_battles} · 小节{section if section is not None else '-'} "
                           f"{done_section}/{count}] 完成：波次={result['waves']} 回合={result['turns']} "
                           f"自动模式={result['mode']}")
                    (run_dir / "progress.json").write_text(
                        json.dumps(summary, ensure_ascii=False, indent=2), encoding="utf-8")
                if not stop and section is not None:
                    # 小节最后一块的章节宝箱也顺手领掉；没有可领宝箱时跳过。
                    try:
                        ui.ensure_panel()
                        ui.scroll_list_top()
                        if ui.is_chest_ready(ui.screenshot()):
                            ui.claim_chest(completed_total)
                    except Exception as exc:
                        ui.log(f"提示：小节末尾宝箱未领取（{exc}），继续下一小节")
            ui.screenshot("final.png")
        finally:
            summary["elapsed_sec"] = round(time.time() - started, 1)
            (run_dir / "summary.json").write_text(
                json.dumps(summary, ensure_ascii=False, indent=2), encoding="utf-8")
            print("\n=== 汇总 ===")
            print(json.dumps(summary, ensure_ascii=False, indent=2))
    return 0 if summary["failed"] == 0 and summary["completed"] == total_battles else 1


if __name__ == "__main__":
    raise SystemExit(main())
