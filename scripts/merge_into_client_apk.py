"""Merge the offline server runtime into the game client APK -> ONE single APK, one package.

Result APK keeps the official package id (com.bilibili.xzgj) and identity (icon/name) and adds:
  * lib/<abi>/*.so            from the .NET Android host (monodroid / monosgen-2.0 / xamarin-app / ...)
  * assemblies/*              .NET assembly store (assemblies.blob + per-ABI blobs + manifest)
  * classes2.dex              the host's dex (MonoRuntimeProvider + generated OfflineService wrapper)
  * assets/patchroot/**       slim patch tree (work/patchroot-lite/assets, 343 files / 356 MB)
  * AndroidManifest.xml       patched: adds
        <uses-permission WAKE_LOCK / FOREGROUND_SERVICE / FOREGROUND_SERVICE_SPECIAL_USE / POST_NOTIFICATIONS>
        <service com.startrack.offline.server.OfflineService android:process=":offline" ...>
        <provider mono.MonoRuntimeProvider android:process=":offline" ...>
      so the .NET runtime boots in its own ":offline" process of the same app when the game
      client calls startForegroundService(...), and never loads inside Unity's process.
Only ABIs already present in the client APK are populated (client ships armeabi-v7a + x86), so
devices keep picking the 32-bit ABI they always used.

Usage:
    python scripts/merge_into_client_apk.py \
        --client-apk work/client/client.apk \
        --host-apk   src/offline/StarTrack.OfflineHost/bin/Release/net8.0-android/publish/com.startrack.offline.server-Signed.apk \
        --patchroot  work/patchroot-lite/assets \
        --out        work/merged/merged-unsigned.apk
"""
import argparse
import os
import struct
import sys
import zipfile

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import axml  # noqa: E402
from offline_permissions import UNNEEDED_FEATURES, UNNEEDED_PERMISSIONS  # noqa: E402

ANDROID_NS = "http://schemas.android.com/apk/res/android"
RES_LABEL = 0x01010001
RES_NAME = 0x01010003
RES_PROCESS = 0x01010011
RES_AUTHORITIES = 0x01010018
RES_EXTRACT_NATIVE_LIBS = 0x010104ea
RES_VERSION_CODE = 0x0101021b
RES_VERSION_NAME = 0x0101021c
# 组件类名（相对名按“原包名”展开成绝对类名；改包名后 Java 类仍在原命名空间里）
COMPONENT_TAGS = ("application", "activity", "activity-alias", "service", "receiver", "provider")
# 默认改成的离线版包名：联机版仍占 com.bilibili.xzgj，离线版用 .offline 后缀可与之同时安装
OFFLINE_PACKAGE = "com.bilibili.xzgj.offline"
# 桌标/应用列表显示名（与联机版区分）。原 manifest 的 android:label 指向资源 @0x7f060092（英雄传说：星之轨迹），
# 这里在 AXML 里把它改成字面量字符串，不动 resources.arsc 里的原资源（游戏内仍按原名显示）。
OFFLINE_LABEL = "英雄传说：星之轨迹 离线版"
FGS_SPECIAL_USE = 0x40000000
SERVICE_NAME = "com.startrack.offline.server.OfflineService"
# 第二层 APK 增量更新的安装确认页：点「新版本已就绪」通知后由它把 PackageInstaller session 提交给系统；
# 必须和 MonoRuntimeProvider 同在 :offline 进程，否则主进程（Unity）里没有 Mono 运行时。
UPDATE_ACTIVITY_NAME = "com.startrack.offline.server.UpdateInstallActivity"
PROVIDER_AUTHORITY_SUFFIX = ".mono.MonoRuntimeProvider.__mono_init__"
# 官方启动页 AskPermissionActivity2 会对 Permission.ALL（37 个权限，含大量未声明权限/受限权限）
# 一次性 requestPermissions，部分机型/OEM 上权限回调不返回会让 Unity 永远起不来（黑屏）。
# 离线版把 MAIN/LAUNCHER 直接挂到它拿完权限后本来就要跳转的 Unity MainActivity 上，启动不再经过权限页。
LAUNCHER_SOURCE_ACTIVITY = "com.bilibili.xzgj.AskPermissionActivity2"
LAUNCHER_TARGET_ACTIVITY = "com.bilibili.xzgj.MainActivity"

EXTRA_PERMISSIONS = [
    "android.permission.WAKE_LOCK",
    "android.permission.FOREGROUND_SERVICE",
    "android.permission.FOREGROUND_SERVICE_SPECIAL_USE",
    "android.permission.POST_NOTIFICATIONS",
    # Android 8+ 自更新安装 APK 需要；安装时系统仍会弹一次确认（非系统签名应用无法静默安装）
    "android.permission.REQUEST_INSTALL_PACKAGES",
]


def attr_template(host_ax, elem_name, attr_name):
    """Find an attribute (as parsed from the host manifest) inside <elem_name>."""
    for i, nd in enumerate(host_ax.nodes):
        if nd.kind == "start" and host_ax.s(nd.name) == elem_name:
            for a in nd.attrs:
                if host_ax.s(a.name) == attr_name:
                    return a
    return None


def patch_manifest(client_bytes, host_bytes, new_package=None, version_code=None, version_name=None):
    ax = axml.parse(client_bytes)
    host_ax = axml.parse(host_bytes)

    def attr_str(nd, attr_name):
        """android:<attr_name> (or plain attr_name) string value of a node, or None."""
        for a in nd.attrs:
            rid = ax.res_id_of_attr(a.name)
            if (rid == RES_NAME or ax.s(a.name) == attr_name) and a.data_type == axml.TYPE_STRING:
                return ax.s(a.data)
        return None

    # ---- 删除离线单机版用不到的权限 / 硬件特性（统一名单见 offline_permissions.py） ----
    drop = set()
    removed = []
    i = 0
    while i < len(ax.nodes):
        nd = ax.nodes[i]
        tag = ax.s(nd.name) if nd.kind == "start" else None
        if tag in ("uses-permission", "uses-permission-sdk-23", "uses-feature"):
            end = axml.find_end_of(ax, i)
            name = attr_str(nd, "name")
            unwanted = (name in UNNEEDED_FEATURES) if tag == "uses-feature" else (name in UNNEEDED_PERMISSIONS)
            if unwanted:
                drop.update(range(i, end + 1))
                removed.append(name)
            i = end + 1
        else:
            i += 1
    if drop:
        ax.nodes = [nd for idx, nd in enumerate(ax.nodes) if idx not in drop]
        print("dropped permissions/features: %s" % ", ".join(sorted(set(removed))))

    # ---- 启动跳过 AskPermissionActivity2 权限页：把 MAIN/LAUNCHER intent-filter 移到 MainActivity ----
    def find_activity(class_name):
        for idx, nd in enumerate(ax.nodes):
            if nd.kind == "start" and ax.s(nd.name) == "activity" and attr_str(nd, "name") == class_name:
                return idx
        return -1

    def is_launcher_filter(start, end):
        has_main = has_launcher = False
        for k in range(start + 1, end):
            n2 = ax.nodes[k]
            if n2.kind == "start" and ax.s(n2.name) in ("action", "category"):
                v = attr_str(n2, "name")
                if v == "android.intent.action.MAIN":
                    has_main = True
                elif v == "android.intent.category.LAUNCHER":
                    has_launcher = True
        return has_main and has_launcher

    src = find_activity(LAUNCHER_SOURCE_ACTIVITY)
    dst = find_activity(LAUNCHER_TARGET_ACTIVITY)
    if src >= 0 and dst >= 0:
        src_end = axml.find_end_of(ax, src)
        ranges = []
        i = src + 1
        while i < src_end:
            nd = ax.nodes[i]
            if nd.kind == "start" and ax.s(nd.name) == "intent-filter":
                end = axml.find_end_of(ax, i)
                if is_launcher_filter(i, end):
                    ranges.append((i, end))
                i = end + 1
            else:
                i += 1
        if ranges:
            moved = []
            drop = set()
            for s, e in ranges:
                moved.extend(ax.nodes[s:e + 1])
                drop.update(range(s, e + 1))
            ax.nodes = [nd for idx, nd in enumerate(ax.nodes) if idx not in drop]
            dst = find_activity(LAUNCHER_TARGET_ACTIVITY)
            dst_end = axml.find_end_of(ax, dst)
            target_has = False
            i = dst + 1
            while i < dst_end:
                nd = ax.nodes[i]
                if nd.kind == "start" and ax.s(nd.name) == "intent-filter":
                    end = axml.find_end_of(ax, i)
                    if is_launcher_filter(i, end):
                        target_has = True
                    i = end + 1
                else:
                    i += 1
            if not target_has:
                ax.nodes[dst_end:dst_end] = moved
                print("launcher activity: %s -> %s (skip permission-gate page)"
                      % (LAUNCHER_SOURCE_ACTIVITY, LAUNCHER_TARGET_ACTIVITY))

    # android namespace uri index (from the document's own namespace declarations)
    ns_idx = None
    for nd in ax.nodes:
        if nd.kind == "start_ns" and ax.s(nd.ns) == ANDROID_NS:
            ns_idx = nd.ns
            break
    if ns_idx is None:
        raise RuntimeError("android namespace not found in client manifest")
    uri_of = lambda: ns_idx  # noqa: E731

    def attr_by_example(elem, attr_name, host_elem=None):
        t = attr_template(host_ax, host_elem or elem, attr_name)
        if t is None:
            raise RuntimeError("no template for %s/@%s in host manifest" % (host_elem or elem, attr_name))
        return t

    def make_attr(template_attr, host_ax_ref, value=None, int_value=None, name=None, res_id=None):
        """Clone a host attr into the client pool. value=str -> string attr; int_value -> int attr."""
        nm = name if name is not None else host_ax_ref.s(template_attr.name)
        rid = res_id if res_id is not None else (host_ax_ref.res_id_of_attr(template_attr.name) or 0)
        name_idx = ax.str_index(nm, res_id=rid if rid else None)
        if value is not None:
            si = ax.str_index(value)
            return axml.Attr(ns_idx, name_idx, si, axml.TYPE_STRING, si)
        data_type = template_attr.data_type
        if data_type == axml.TYPE_STRING:
            data_type = axml.TYPE_INT_DEC
        data = (int_value if int_value is not None else template_attr.data) & 0xFFFFFFFF
        return axml.Attr(ns_idx, name_idx, axml.NO_INDEX, data_type, data)

    def start_el(name, attrs, line=0):
        return axml.Node("start", line, axml.NO_INDEX, axml.NO_INDEX, ax.str_index(name), attrs)

    def end_el(name, line=0):
        return axml.Node("end", line, axml.NO_INDEX, axml.NO_INDEX, ax.str_index(name))

    # locate <application> and existing permissions
    app_idx = axml.find_child(ax, "manifest", "application")
    if app_idx < 0:
        raise RuntimeError("no <application> in client manifest")
    app_end = axml.find_end_of(ax, app_idx)

    existing_perms = set()
    for nd in ax.nodes:
        if nd.kind == "start" and ax.s(nd.name) == "uses-permission":
            for a in nd.attrs:
                if ax.s(a.name) == "name" and a.data_type == axml.TYPE_STRING:
                    existing_perms.add(ax.s(a.data))

    # Android's styled-attribute lookup (Resources.obtainAttributes -> AssetManager.applyStyle)
    # does a binary search over the element's attributes and expects them sorted by resource id
    # ascending (aapt2 emits them in that order).  Keep that invariant or attrs like
    # android:process silently read as absent!
    def sort_attrs(attrs):
        return sorted(attrs, key=lambda a: ax.res_id_of_attr(a.name) or 0xFFFFFFFF)

    new_nodes = []
    p_name_t = attr_by_example("uses-permission", "name")
    for perm in EXTRA_PERMISSIONS:
        if perm in existing_perms:
            continue
        pa = make_attr(p_name_t, host_ax, value=perm)
        new_nodes.append(start_el("uses-permission", [pa]))
        new_nodes.append(end_el("uses-permission"))

    # ---- <service> ----
    svc_attrs = []
    svc_attrs.append(make_attr(attr_by_example("service", "name"), host_ax, value=SERVICE_NAME))
    exp_t = attr_by_example("service", "exported")
    svc_attrs.append(make_attr(exp_t, host_ax, int_value=0))  # exported=false: same app only
    svc_attrs.append(make_attr(attr_by_example("service", "foregroundServiceType"), host_ax, int_value=FGS_SPECIAL_USE))
    # android:process=":offline" — not present in host manifest, build manually
    proc_s = ax.str_index(":offline")
    svc_attrs.append(axml.Attr(ns_idx, ax.str_index("process", res_id=RES_PROCESS), proc_s, axml.TYPE_STRING, proc_s))

    md_name_t = attr_by_example("meta-data", "name", "meta-data")
    md_val_t = attr_by_example("meta-data", "value", "meta-data")
    md_attrs = [
        make_attr(md_name_t, host_ax, value="android.app.PROPERTY_SPECIAL_USE_FGS_SUBTYPE"),
        make_attr(md_val_t, host_ax, value="local offline game server"),
    ]
    new_nodes.append(start_el("service", sort_attrs(svc_attrs)))
    new_nodes.append(start_el("meta-data", md_attrs))
    new_nodes.append(end_el("meta-data"))
    new_nodes.append(end_el("service"))

    # ---- <activity UpdateInstallActivity> (second-layer APK self-update installer) ----
    proc_s = ax.str_index(":offline")
    act_attrs = [
        make_attr(attr_by_example("activity", "name"), host_ax, value=UPDATE_ACTIVITY_NAME),
        make_attr(attr_by_example("activity", "exported"), host_ax, int_value=0),
    ]
    act_theme = attr_template(host_ax, "activity", "theme")
    if act_theme is not None:
        act_attrs.append(make_attr(act_theme, host_ax, int_value=act_theme.data))
    act_attrs.append(axml.Attr(ns_idx, ax.str_index("process", res_id=RES_PROCESS), proc_s, axml.TYPE_STRING, proc_s))
    new_nodes.append(start_el("activity", sort_attrs(act_attrs)))
    new_nodes.append(end_el("activity"))

    # ---- <provider mono.MonoRuntimeProvider> ----
    pkg_name = None
    for nd in ax.nodes:
        if nd.kind == "start" and ax.s(nd.name) == "manifest":
            for a in nd.attrs:
                if ax.s(a.name) == "package" and a.data_type == axml.TYPE_STRING:
                    pkg_name = ax.s(a.data)
    if not pkg_name:
        raise RuntimeError("no package attr in client manifest")

    # optional package rename (offline build uses com.bilibili.xzgj.offline so it can be installed
    # side by side with the online build that owns com.bilibili.xzgj):
    #   * <manifest package> -> new package
    #   * component android:name: java classes stay in the ORIGINAL namespace, so relative names
    #     (".Foo" / "Foo") must be expanded against old_pkg before the package attr changes
    #   * provider authorities / custom permission names that embed old_pkg -> re-prefix
    old_pkg = pkg_name
    if new_package and new_package != old_pkg:
        def set_str_attr(a, s):
            si = ax.str_index(s)
            a.raw = si
            a.data_type = axml.TYPE_STRING
            a.data = si

        for nd in ax.nodes:
            if nd.kind != "start":
                continue
            tag = ax.s(nd.name)
            for a in nd.attrs:
                rid = ax.res_id_of_attr(a.name)
                if a.data_type != axml.TYPE_STRING:
                    continue
                if tag == "manifest" and ax.s(a.name) == "package":
                    set_str_attr(a, new_package)
                elif rid == RES_NAME and tag in COMPONENT_TAGS:
                    v = ax.s(a.data)
                    if v.startswith("."):
                        set_str_attr(a, old_pkg + v)
                    elif "." not in v:
                        set_str_attr(a, old_pkg + "." + v)
                elif rid == RES_AUTHORITIES:
                    v = ax.s(a.data)
                    if v == old_pkg or v.startswith(old_pkg + "."):
                        set_str_attr(a, new_package + v[len(old_pkg):])
                elif tag in ("permission", "uses-permission", "uses-permission-sdk-23") and rid == RES_NAME:
                    v = ax.s(a.data)
                    if v.startswith(old_pkg + "."):
                        set_str_attr(a, new_package + v[len(old_pkg):])
        print("package renamed: %s -> %s" % (old_pkg, new_package))
        pkg_name = new_package

    # 第二层 APK 增量更新依赖 versionCode 递增（PackageInstaller 只接受更高版本覆盖同签名包）；
    # 官方客户端的 versionCode=322 保留为基线，离线版每次发新 APK 由 build_merged_apk.ps1
    # 从 scripts/offline-version.txt 取新值写进 manifest。
    if version_code:
        manifest_node = next(n for n in ax.nodes if n.kind == "start" and ax.s(n.name) == "manifest")
        replaced = False
        for a in manifest_node.attrs:
            if ax.res_id_of_attr(a.name) == RES_VERSION_CODE:
                a.raw = axml.NO_INDEX
                a.data_type = axml.TYPE_INT_DEC
                a.data = version_code & 0xFFFFFFFF
                replaced = True
        if not replaced:
            vc_idx = ax.str_index("versionCode", res_id=RES_VERSION_CODE)
            manifest_node.attrs.append(axml.Attr(ns_idx, vc_idx, axml.NO_INDEX, axml.TYPE_INT_DEC,
                                                 version_code & 0xFFFFFFFF))
        manifest_node.attrs = sort_attrs(manifest_node.attrs)

    if version_name:
        manifest_node = next(n for n in ax.nodes if n.kind == "start" and ax.s(n.name) == "manifest")
        replaced = False
        for a in manifest_node.attrs:
            if ax.res_id_of_attr(a.name) == RES_VERSION_NAME:
                si = ax.str_index(version_name)
                a.raw = si
                a.data_type = axml.TYPE_STRING
                a.data = si
                replaced = True
        if not replaced:
            vn_idx = ax.str_index("versionName", res_id=RES_VERSION_NAME)
            si = ax.str_index(version_name)
            manifest_node.attrs.append(axml.Attr(ns_idx, vn_idx, si, axml.TYPE_STRING, si))
        manifest_node.attrs = sort_attrs(manifest_node.attrs)

    prov_attrs = [
        make_attr(attr_by_example("provider", "name"), host_ax, value="mono.MonoRuntimeProvider"),
        make_attr(attr_by_example("provider", "exported"), host_ax, int_value=0),
        make_attr(attr_by_example("provider", "authorities"), host_ax, value=pkg_name + PROVIDER_AUTHORITY_SUFFIX),
        make_attr(attr_by_example("provider", "initOrder"), host_ax, int_value=1999999999),
    ]
    prov_attrs.append(axml.Attr(ns_idx, ax.str_index("process", res_id=RES_PROCESS), proc_s, axml.TYPE_STRING, proc_s))
    new_nodes.append(start_el("provider", sort_attrs(prov_attrs)))
    new_nodes.append(end_el("provider"))

    # insert: permissions before <application>, service/provider before </application>
    nodes = ax.nodes
    perms_nodes = []
    rest_nodes = []
    seen_rest = False
    for n in new_nodes:
        is_perm = n.kind in ("start", "end") and ax.s(n.name) == "uses-permission"
        if not seen_rest and is_perm:
            perms_nodes.append(n)
        else:
            seen_rest = True
            rest_nodes.append(n)
    ax.nodes = nodes[:app_idx] + perms_nodes + nodes[app_idx:app_end] + rest_nodes + nodes[app_end:]

    # ensure android:extractNativeLibs=true on <application> (so the added .so are installed/extracted)
    app_node = next(n for n in ax.nodes if n.kind == "start" and ax.s(n.name) == "application")
    if not any(ax.s(a.name) == "extractNativeLibs" for a in app_node.attrs):
        true_s = 0xFFFFFFFF
        app_node.attrs.append(axml.Attr(ns_idx, ax.str_index("extractNativeLibs", res_id=RES_EXTRACT_NATIVE_LIBS),
                                        axml.NO_INDEX, axml.TYPE_INT_BOOLEAN, true_s))
    app_node.attrs = sort_attrs(app_node.attrs)

    # offline branding: every android:label (application / activity / activity-alias) -> literal string
    label_s = ax.str_index(OFFLINE_LABEL)
    for nd in ax.nodes:
        if nd.kind == "start" and ax.s(nd.name) in ("application", "activity", "activity-alias"):
            for a in nd.attrs:
                if ax.res_id_of_attr(a.name) == RES_LABEL:
                    a.raw = label_s
                    a.data_type = axml.TYPE_STRING
                    a.data = label_s

    # sanity: every start element's attributes must be sorted ascending by resource id
    for nd in ax.nodes:
        if nd.kind == "start":
            ids = [ax.res_id_of_attr(a.name) for a in nd.attrs]
            real = [i for i in ids if i]
            if real != sorted(real):
                raise RuntimeError("unsorted attrs in <%s>: %s" % (ax.s(nd.name), [hex(i) for i in ids]))

    return axml.serialize(ax)


def abis_of(zf):
    abis = set()
    for n in zf.namelist():
        if n.startswith("lib/"):
            parts = n.split("/")
            if len(parts) > 2:
                abis.add(parts[1])
    return abis


def build(client_apk, host_apk, patchroot, out_path, new_package=None, version_code=None, version_name=None):
    cz = zipfile.ZipFile(client_apk)
    hz = zipfile.ZipFile(host_apk)
    client_abis = sorted(abis_of(cz))
    print("client ABIs:", client_abis)
    client_names = set(cz.namelist())

    # host entries to merge
    add = []  # (arcname, source_zip_or_path, kind)
    for info in hz.infolist():
        n = info.filename
        if n.startswith("lib/"):
            abi = n.split("/")[1]
            if abi in client_abis:
                if n in client_names:
                    raise RuntimeError("lib name conflict: " + n)
                add.append((n, ("zip", hz, n), True))
        elif n.startswith("assemblies/"):
            if n in client_names:
                raise RuntimeError("assemblies conflict: " + n)
            # only per-ABI blobs for ABIs the client ships
            parts = n.split("/")
            if len(parts) == 2 and parts[1].startswith("assemblies.") and parts[1].endswith(".blob") and parts[1] != "assemblies.blob":
                abi_part = parts[1][len("assemblies."):-len(".blob")]
                abi = {"armeabi_v7a": "armeabi-v7a", "arm64_v8a": "arm64-v8a"}.get(abi_part, abi_part)
                if abi not in client_abis:
                    print("  skip (ABI not in client):", n)
                    continue
            add.append((n, ("zip", hz, n), True))
        elif n == "classes.dex":
            add.append(("classes2.dex", ("zip", hz, n), True))
        elif n.startswith("assets/data/") and not n.endswith("/"):
            # 服务端只读 overlay（battle-rosters.json / social.json）：由 OfflineServerRuntime
            # 在首启从本 APK 的 assets/data 释放到 FilesDir/data。目录项跳过，assets/client.apk 不要。
            if n in client_names:
                raise RuntimeError("assets/data conflict: " + n)
            add.append((n, ("zip", hz, n), True))
    # patchroot
    proot_count = 0
    proot_bytes = 0
    for dp, _dn, fn in os.walk(patchroot):
        for f in fn:
            p = os.path.join(dp, f)
            rel = os.path.relpath(p, patchroot).replace("\\", "/")
            arc = "assets/patchroot/" + rel
            add.append((arc, ("path", p, None), False))
            proot_count += 1
            proot_bytes += os.path.getsize(p)

    new_manifest = patch_manifest(cz.read("AndroidManifest.xml"), hz.read("AndroidManifest.xml"), new_package, version_code, version_name)
    print("new manifest bytes:", len(new_manifest))

    os.makedirs(os.path.dirname(out_path), exist_ok=True)
    written = set()
    with zipfile.ZipFile(out_path, "w", allowZip64=True) as zout:
        def put_stream(arcname, opener, compress_type):
            zi = zipfile.ZipInfo(arcname, date_time=(2020, 4, 23, 0, 0, 0))
            zi.compress_type = compress_type
            zi.external_attr = 0o644 << 16
            with zout.open(zi, "w") as dst:
                with opener() as src:
                    while True:
                        b = src.read(4 * 1024 * 1024)
                        if not b:
                            break
                        dst.write(b)
            written.add(arcname)

        n_copied = 0
        for info in cz.infolist():
            n = info.filename
            if n in written:
                continue
            if n == "AndroidManifest.xml":
                zi = zipfile.ZipInfo(n, date_time=info.date_time)
                zi.compress_type = info.compress_type
                zi.external_attr = info.external_attr
                zout.writestr(zi, new_manifest)
                written.add(n)
                continue
            zi = zipfile.ZipInfo(n, date_time=info.date_time)
            zi.compress_type = info.compress_type
            zi.external_attr = info.external_attr
            with zout.open(zi, "w") as dst:
                with cz.open(info) as src:
                    while True:
                        b = src.read(4 * 1024 * 1024)
                        if not b:
                            break
                        dst.write(b)
            written.add(n)
            n_copied += 1

        for arc, src, stored in add:
            if arc in written:
                raise RuntimeError("duplicate entry " + arc)
            if src[0] == "zip":
                put_stream(arc, (lambda z=src[1], nm=src[2]: z.open(nm)), zipfile.ZIP_STORED)
            else:
                put_stream(arc, (lambda p=src[1]: open(p, "rb")), zipfile.ZIP_STORED)

    print("merged: copied %d client entries, added %d entries (patchroot %d files / %.1f MB)"
          % (n_copied, len(add), proot_count, proot_bytes / 1048576))
    print("out:", out_path, "%.1f MB" % (os.path.getsize(out_path) / 1048576))


def main():
    ap = argparse.ArgumentParser()
    root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
    ap.add_argument("--client-apk", default=os.path.join(root, "work", "client", "client.apk"))
    ap.add_argument("--host-apk", default=os.path.join(root, "src", "offline", "StarTrack.OfflineHost", "bin", "Release",
                                                       "net8.0-android", "publish", "com.startrack.offline.server-Signed.apk"))
    ap.add_argument("--patchroot", default=os.path.join(root, "work", "patchroot-lite", "assets"))
    ap.add_argument("--out", default=os.path.join(root, "work", "merged", "merged-unsigned.apk"))
    ap.add_argument("--package", default=OFFLINE_PACKAGE,
                    help="离线版包名（默认 %s；设为空串则保留客户端原包名 com.bilibili.xzgj）" % OFFLINE_PACKAGE)
    ap.add_argument("--version-code", type=int, default=None,
                    help="覆盖 APK 的 android:versionCode（第二层增量更新要求每次发版递增；默认不改）")
    ap.add_argument("--version-name", default=None,
                    help="覆盖 APK 的 android:versionName（离线版自身发行版本号，如 1.3.1）")
    args = ap.parse_args()
    for p in (args.client_apk, args.host_apk):
        if not os.path.isfile(p):
            print("missing:", p)
            return 1
    if not os.path.isdir(args.patchroot):
        print("missing patchroot:", args.patchroot)
        return 1
    build(args.client_apk, args.host_apk, args.patchroot, args.out, args.package or None, args.version_code, args.version_name)
    return 0


if __name__ == "__main__":
    sys.exit(main())