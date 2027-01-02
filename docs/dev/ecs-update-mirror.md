# 国内更新源（阿里云 ECS + update.sunreal.asia）

> 2027-01-01/02 接入记录。状态：**测试源已就绪，未切换正式分发**——没有发 GitHub 新版本、没有改客户端默认清单地址；等本地模拟器测试走通后再决定正式切换（见文末待办）。更新机制详见 [hot-update.md](hot-update.md)，发布铁律见 [AGENTS.md](../../AGENTS.md)。

## 为什么要有这页

GitHub raw / release 对国内普通用户基本不可用（25 MB 的 `.stap` 几乎下不动）。目前已搭好一个国内更新源：阿里云 ECS 托管 `apk-update.json` 暂存清单 + STP2 通用补丁，HTTPS 域名 `https://update.sunreal.asia`。

现状一句话：

- 服务器端链路已通：`https://update.sunreal.asia/apk-update.json`（vc333 暂存清单）和 `https://update.sunreal.asia/files/StarTrack-Offline-1.3.1-universal-vc333.stap` 均 200，远端 sha256 与清单一致。
- 客户端默认清单仍是 GitHub 两个地址；普通用户要走到 ECS 需要下个版本改客户端默认候选（模拟器测试可用 `update-source.txt` 覆盖，见下文）。
- 第一层资源热更（`patch` 分支 manifest / 资源包）尚未镜像到 ECS。
- 本轮没有发布任何 GitHub Release，也没有推 `update` / `patch` 分支。
- 仓库版本进度已超过 vc333（2027-01-02 已有 vc34x 测试包）；ECS 上放的是 2027-01-01 的 vc333 暂存包，测新构建要按需替换 `files/` 与清单。

## 接入方式：Workbench CLI（免公网 SSH）

本机（Windows，`C:\Users\10922`）已安装阿里云官方 Workbench CLI：

- 二进制：`C:\Program Files\workbench\workbench.exe`（v1.0.6）
- 安装命令（管理员 PowerShell）：`irm https://workbench-cli.oss-cn-hangzhou.aliyuncs.com/install.ps1 | iex`（脚本从官方 OSS 下载并校验 sha256）
- 凭证：`~/.workbench/config.json`，当前 `default` profile 为 **AK 模式的全权限 AccessKey**（用户配置）。不要把 AK/SK 写进仓库或聊天；部署稳定后建议换成只带最小权限策略的 RAM 用户（策略见附录）。

常用命令（实例 `i-2ze26cq60mz6kmpka2yb`，地域 `cn-beijing`，CLI 可从实例 ID 自动推断地域）：

```bash
# Git Bash 里必须设 MSYS_NO_PATHCONV=1，否则 /tmp/... 这类远程路径会被 MSYS 转成 Windows 本地路径
WB="/c/Program Files/workbench/workbench.exe"
export MSYS_NO_PATHCONV=1

"$WB" list ecs -r cn-beijing --output json
"$WB" exec -i i-2ze26cq60mz6kmpka2yb -c "uname -a && df -h" --timeout 30 --output json
"$WB" exec -i i-2ze26cq60mz6kmpka2yb -c "systemctl status nginx --no-pager" --timeout 30 --output json
"$WB" upload <本地文件> <远端路径> -i i-2ze26cq60mz6kmpka2yb          # 远端已存在会交互确认，非交互用 -f
"$WB" upload -f <本地文件> <远端路径> -i i-2ze26cq60mz6kmpka2yb
"$WB" download <远端文件> <本地目录> -i i-2ze26cq60mz6kmpka2yb
"$WB" connect -i i-2ze26cq60mz6kmpka2yb                            # 交互式 PTY（Ctrl+D 退出）
```

注意：

- Workbench CLI 只支持 **Linux** 实例；`exec` 默认用户 `root`、默认超时 30s，`--output json` 返回 `{stdout, stderr, exit_code}` 并透传远端退出码。
- `upload` / `download` 走 OSS 中转（本机需能访问 `*.aliyuncs.com`；实例需能访问地域 OSS 内网端点）。
- 每次 `exec` 是独立 shell，不继承上次的 `cd` / 环境变量；要连续操作就用 `&&` / `;` 串起来。
- 2027-01-01 用临时 Python 脚本（AK + HMAC-SHA1 RPC 签名）调用 ECS API 2014-05-26 与阿里云解析 API 2015-01-09 做过安全组和 DNS 操作；脚本未入库，需要时可重写。

## 实例 / 网络 / 带宽

| 项 | 值 |
| --- | --- |
| 地域 | `cn-beijing`（华北 2 北京） |
| 实例 ID | `i-2ze26cq60mz6kmpka2yb` |
| 规格 | `ecs.e-c1m1.large`：2 vCPU / 2 GB 内存 |
| 系统 | Alibaba Cloud Linux 3（OpenAnolis Edition，x86_64，kernel 5.10） |
| 磁盘 | 系统盘 40G，约 33G 可用 |
| 公网 IP | `47.95.66.162`（私网 `172.17.64.137`） |
| 带宽 / 计费 | **固定带宽 3 Mbps（PayByBandwidth，包年包月）**，实测下载约 0.44–0.51 MB/s |
| 安全组 | `sg-2ze17qoejzw22ckcs9l4`（VPC `vpc-2ze74tg1sj5wnc7vm7fhq`） |
| 已装服务 | nginx 1.24（`systemctl enable --now nginx`，监听 80/443）；SELinux disabled、firewalld inactive |

带宽影响：

- 25 MB `.stap` 单人下载约 1 分钟；多人同时下载会抢 3 Mbps。
- 完整 APK 约 1.55 GB 在这台 ECS 上下载要 1 小时左右，**不放 ECS**，清单里 `apk.url` 保持 GitHub。
- 用户面扩大后建议：ECS 作源站 + 阿里云 CDN（`update.sunreal.asia` 已备案，可作 CDN 自定义域名；版本化文件名可长缓存，缓存命中不占 ECS 带宽；CDN 流量约 0.2–0.25 元/GB），或升级带宽。

安全组现状（2027-01-01 查）：

- 入方向原本已放行 `80`（`0.0.0.0/0`）；当天用 ECS API 新增 `TCP 443`（`0.0.0.0/0`，Description `startrack-update https`）。
- **遗留风险（待用户确认后清理）**：`6379`(redis)、`3306`(mysql)、`21`(ftp)、`3389`(rdp)、`8080`、`7000/9000`(frp)、`9090` 全部对 `0.0.0.0/0` 开放；`22` 也是 `0.0.0.0/0`。当前实际只有 sshd(22) 和 nginx(80/443) 在监听，但规则本身建议收掉不用的。

## DNS / HTTPS

- 主域 `sunreal.asia`：已 ICP 备案，DNS 在阿里云解析。
- **注意**：`xzgj.sunreal.asia` 原本已有一条 A 记录指向 `49.232.71.4`（腾讯云 IP，22 端口在监听，80/443 无响应）。按用户选择保留不动，改用新子域：
  - `update.sunreal.asia` A → `47.95.66.162`，TTL 600（RecordId `2138887131732219904`，2027-01-01 添加）。用 223.5.5.5 验证解析生效。
- 证书：Let's Encrypt（certbot 1.22，EPEL），路径 `/etc/letsencrypt/live/update.sunreal.asia/{fullchain,privkey}.pem`；有效期 2027-01-01 → 2027-04-01。
  - 首次签发：`certbot certonly --webroot -w /srv/startrack-update -d update.sunreal.asia --agree-tos --register-unsafely-without-email --no-eff-email --non-interactive`（未设 email；要补可 `certbot update_account --email ...`）。
  - 自动续期：`certbot-renew.timer` 已 `enable --now`（下次运行 2027-01-02 01:33 CST）；deploy hook `/etc/letsencrypt/renewal-hooks/deploy/reload-nginx.sh` 在续期后 `systemctl reload nginx`；`certbot renew --dry-run` 通过。
- nginx 配置：`/etc/nginx/conf.d/startrack-update.conf`（本机暂存副本 `work/ecs-stage/startrack-update.conf`）：
  - `80`：保留 `/.well-known/acme-challenge/`（root `/srv/startrack-update`，续期验证用），其余 301 → `https://update.sunreal.asia$request_uri`；
  - `443 ssl http2`：`server_name update.sunreal.asia`，静态根 `/srv/startrack-update`；
  - `location = /apk-update.json` → `Cache-Control: no-cache, max-age=60`；
  - `location /files/` → `Cache-Control: public, max-age=31536000, immutable`（版本化文件名，长缓存；以后接 CDN 也用这个策略）；
  - 其余路径返回 404；日志在 `/var/log/nginx/`。
  - 改配置：本机改 `work/ecs-stage/startrack-update.conf` → `workbench upload -f ... /etc/nginx/conf.d/startrack-update.conf` → `workbench exec ... -c "nginx -t && systemctl reload nginx"`。

## 服务器目录与当前文件

`/srv/startrack-update/`：

| 路径 | 内容 |
| --- | --- |
| `apk-update.json` | vc333 暂存清单：`universal.url = https://update.sunreal.asia/files/StarTrack-Offline-1.3.1-universal-vc333.stap`，`apk.url` 仍指 GitHub Release，`patches: []` |
| `files/StarTrack-Offline-1.3.1-universal-vc333.stap` | 25,848,544 字节，sha256 `9131ce2b4a8df69886765aeffea0ba53cdf8f875368d80ea632eca02b7cea78b` |

本机暂存副本（`work/` 不入 git）：

- `work/ecs-stage/apk-update.json`：从 `dist/apk-update.json` 派生，仅把 `universal.url` 换成了 ECS 域名；
- `work/ecs-stage/startrack-update.conf`：服务器 nginx 配置副本。

手工更新步骤（正式发布脚本接入前）：

```bash
# 1) 本地生成/修改暂存清单（把 universal.url 指向新版本化文件名，apk.url 维持 GitHub）
# 2) 上传（覆盖已存在文件必须加 -f）
export MSYS_NO_PATHCONV=1
WB="/c/Program Files/workbench/workbench.exe"
"$WB" upload -f work/ecs-stage/apk-update.json /srv/startrack-update/apk-update.json -i i-2ze26cq60mz6kmpka2yb
"$WB" upload -f work/release-apks/StarTrack-Offline-<versionName>-universal-vc<N>.stap /srv/startrack-update/files/StarTrack-Offline-<versionName>-universal-vc<N>.stap -i i-2ze26cq60mz6kmpka2yb
# 3) 校验
curl -s https://update.sunreal.asia/apk-update.json
curl -sI https://update.sunreal.asia/files/StarTrack-Offline-<versionName>-universal-vc<N>.stap
```

## 已验证（2027-01-01，本机公网，仅服务器端）

- `http://update.sunreal.asia/apk-update.json` → 301，Location `https://update.sunreal.asia/apk-update.json`
- `https://update.sunreal.asia/apk-update.json` → 200，JSON 中 `universal.url` 指向 ECS 域名，sha256/size 正确
- `https://update.sunreal.asia/files/StarTrack-Offline-1.3.1-universal-vc333.stap` → 200，`Content-Length: 25848544`，`Cache-Control: public, max-age=31536000, immutable`，`Accept-Ranges: bytes`
- Range 206 实测约 0.44–0.51 MB/s（3 Mbps 上限）；TLS 校验通过（`ssl_verify_result=0`），证书 `CN=update.sunreal.asia`、issuer Let's Encrypt
- 远端 `sha256sum` = 清单 `universal.sha256` = `9131ce2b…`
- `certbot renew --dry-run` 成功
- **未验证**：客户端 / 模拟器走 ECS 更新的完整流程（待模拟器测试）。

## 模拟器测试（update-source.txt 覆盖）

不发布 GitHub、不改客户端，可以先用设备端覆盖源验证：

1. 模拟器里装旧版（`versionCode < 333` 且 ≥ 326，vc323–vc325 不支持 STP2 通用补丁；例如 `dist/StarTrack-Offline-1.3.0.apk` = vc332）。
2. 往合并后 App 的外部文件目录放 `update-source.txt`（一行 URL；`ApkUpdateManager` 优先读外部目录的覆盖文件）：
   - 路径：`/storage/emulated/0/Android/data/com.bilibili.xzgj.offline/files/update-source.txt`
   - 内容：`https://update.sunreal.asia/apk-update.json`

```bash
adb shell mkdir -p /sdcard/Android/data/com.bilibili.xzgj.offline/files
adb shell "echo 'https://update.sunreal.asia/apk-update.json' > /sdcard/Android/data/com.bilibili.xzgj.offline/files/update-source.txt"
```

3. 启动游戏 / 宿主：后台拉 ECS 清单 → 下载 25 MB `.stap`（约 1 分钟）→ 合成新 APK → 走更新提示 / 安装流程。
   - 日志：`adb logcat | grep -i apk-update` 或 `Android/data/com.bilibili.xzgj.offline/files/logs/server.log` 里的 `apk-update:` 行。
   - 模拟器 `/data` 留约 2 GB 空闲；Android 13+ 需通知权限和「允许安装未知应用」。
   - 走 `universal` 分支时客户端只下载 `.stap`，不会访问 `apk.url`（GitHub）。
   - 测试完删掉 `update-source.txt` 即恢复默认 GitHub 源。

## 待办 / 后续决策（需用户当次批准）

1. 模拟器测试通过后，再改客户端默认候选清单为「ECS 域名优先 + GitHub 回退」（`ApkUpdateManager` / `PatchUpdater` 的 `FallbackManifestUrls`），并重新发版。当前普通用户客户端默认只认 GitHub，`update-source.txt` 只是测试覆盖。
2. 给 `publish_apk.py` 增加 ECS 上传/暂存步骤（或单独脚本），让每次发版自动更新 `/srv/startrack-update/` 的清单 + `.stap`；第一层 `patch`（`publish_patch.py`）如需国内加速也要同样镜像。
3. 安全收尾：把全权限 AK 换成最小权限 RAM 用户；清理安全组不用的开放端口；评估 3 Mbps 带宽是否升级或前置 CDN。
4. 完整 APK 的国内分发不要放这台 3 Mbps ECS，考虑 OSS + CDN（或升级带宽）。

## 附录：Workbench 最小权限 RAM 策略（替代全权限 AK）

```json
{
  "Version": "1",
  "Statement": [
    {"Effect": "Allow", "Action": ["ecs-workbench:*"], "Resource": "*"},
    {"Effect": "Allow", "Action": ["ecs:DescribeInstances", "ecs:DescribeCloudAssistantStatus", "ecs:StartTerminalSession"], "Resource": "*"},
    {"Effect": "Allow", "Action": "ram:CreateServiceLinkedRole", "Resource": "*",
     "Condition": {"StringEquals": {"ram:ServiceName": "workbench.ecs.aliyuncs.com"}}}
  ]
}
```

该策略只覆盖 Workbench CLI 的查看、登录、执行命令；修改安全组、DNS 需要额外授权或在控制台操作（本次是用全权限 AK 直接调 API 做的）。
