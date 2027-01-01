"""离线单机版清单权限策略（客户端清单阶段与合并清单阶段共用同一份名单）。

保留（离线单机版实际需要，见各项注释）：
  * INTERNET                              本机 127.0.0.1 回环服务端 / Unity 网络层
  * ACCESS_NETWORK_STATE / ACCESS_WIFI_STATE  SDK、Unity 启动时的联网状态检测（普通权限，不弹窗）
  * WAKE_LOCK                             Unity 常亮 / :offline 前台服务
  * FOREGROUND_SERVICE,
    FOREGROUND_SERVICE_SPECIAL_USE        :offline 本地服务前台常驻（Android 8+ / 14+）
  * POST_NOTIFICATIONS                    新版本 / 资源更新通知（Android 13+）
  * REQUEST_INSTALL_PACKAGES              第二层 APK 增量更新覆盖安装

以下权限是官方包为 B 站 SDK、支付、分享、语音聊天、防沉迷等申请的，离线单机版用不到；
其中 READ_PHONE_STATE / RECORD_AUDIO / GET_ACCOUNTS / READ+WRITE_EXTERNAL_STORAGE 会在首次
启动弹 5 个权限框（AskPermissionActivity2 对 Permission.ALL 全量 requestPermissions），
部分机型/OEM 上权限回调异常会黑屏；其余为普通/签名权限或特殊权限，删掉可减少安装器展示与风险面。
"""
from __future__ import annotations

UNNEEDED_PERMISSIONS = frozenset({
    # 电话 / 短信（官方包仅申请了 RECEIVE_SMS，SDK 不会用到；Android 16 上曾直接导致启动黑屏）
    "android.permission.READ_PHONE_STATE",
    "android.permission.RECEIVE_SMS",
    # 麦克风：仅游戏内语音聊天（TalkLogic）用，离线单机不用
    "android.permission.RECORD_AUDIO",
    # 存储：游戏只写自己的 Android/data/<包名>/files（API 19+ 不需要存储权限），存档导出也在此目录
    "android.permission.READ_EXTERNAL_STORAGE",
    "android.permission.WRITE_EXTERNAL_STORAGE",
    # 系统账号（B 站 SDK 登录/绑定用；离线版是本地账号）
    "android.permission.GET_ACCOUNTS",
    "android.permission.MANAGE_ACCOUNTS",
    # 悬浮窗 / 修改系统设置 / 读日志 / 任务栈：SDK、支付、分享、统计等零散功能
    "android.permission.SYSTEM_ALERT_WINDOW",
    "android.permission.WRITE_SETTINGS",
    "android.permission.READ_LOGS",
    "android.permission.GET_TASKS",
    "android.permission.CHANGE_CONFIGURATION",
    # 网络开关 / Wi-Fi 开关：游戏只连本机，从不需要主动开/关网络
    "android.permission.CHANGE_NETWORK_STATE",
    "android.permission.CHANGE_WIFI_STATE",
    # NFC / SIM 卡 SmartCard 支付
    "android.permission.NFC",
    "org.simalliance.openmobileapi.SMARTCARD",
    # 蓝牙 / 分享
    "android.permission.BLUETOOTH",
    "android.permission.BLUETOOTH_ADMIN",
})

# 删掉对应权限后 Android 不再从权限推断这些硬件特性；NFC HCE 是显式声明的 required 特性，单独删。
UNNEEDED_FEATURES = frozenset({
    "android.hardware.nfc.hce",
})
