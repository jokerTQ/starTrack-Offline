using System.IO;
using System.Text;
using CommandLine;
using TitanUtil;
using UnityEngine;

namespace Game.Common
{
	public static class GameStartInfo
	{
		public const string OPTION_KEY_PATCH_SERVER = "patch";

		public const string OPTION_KEY_LOGIN_SERVER = "server";

		public const string OPTION_KEY_LOGIN_TOKEN = "token";

		public const string OPTION_KEY_LOGIN_AUTO_ENABLED = "auto";

		public const string OPTION_KEY_LOGIN_SELECTION_ENABLED = "selection";

		public const string OPTION_KEY_LAUNCHER_URL = "launcher";

		public const string OPTION_KEY_PREPAY_URL = "prepay";

		public const string OPTION_KEY_GAME_PLATFORM_TYPE = "gtype";

		public const string OPTION_KEY_WEB_SERVER = "web";

		public const string OPTION_KEY_NS_GAME_KEY = "gamekey";

		public const string URL_PATH = "UrlParameter";

		// 离线单机版（starTrack-Offline）：游戏客户端默认连本机 127.0.0.1:8090 上的离线服务端，
		// 并在启动时顺手把同装的离线服务（com.startrack.offline.server 的前台 Service）拉起来。
		public const string OFFLINE_SERVER_PACKAGE = "com.startrack.offline.server";

		public const string OFFLINE_SERVER_SERVICE = "com.startrack.offline.server.OfflineService";

		public const string OFFLINE_DEFAULT_WEB = "--web http://127.0.0.1:8090 --server StarTrack";

		private static GameStartOptions _options;

		public static bool StartFromWeb { get; private set; }

		public static bool StartFromStandalone { get; private set; }

		public static bool StartFromLauncher { get; private set; }

		public static bool StartFromMobile { get; private set; }

		public static string NintendoGameKey => _options.NintendoGameKey;

		public static string GamePlatformType => _options.GamePlatformType;

		public static string PatchServer => _options.PatchServer;

		public static string LoginServer => _options.LoginServer;

		public static string WebServer => _options.WebServer;

		public static string LoginToken => _options.LoginToken;

		// 离线单机版：登录页恢复官方手动流程——点 START / 登入 用当前账号密码登录；账号 / 密码框点一下
		// 弹 Android 系统原生输入对话框（OfflineNativeInput，Unity 旧式 TouchScreenKeyboard 在 Android 14+/16
		// 不弹输入法），可以随时改账号密码玩多个号（离线服务端首次登录自动建号，密码即该号凭据）。
		// 下面两个常量只是「首次安装、没有任何记录时」的默认预填（player / player），不是写死账号。
		public const string OFFLINE_DEFAULT_ACCOUNT = "player";

		public const string OFFLINE_DEFAULT_PASSWORD = "player";

		// false：不再自动点 START 登录（以前写死 player/player 自动登录，玩家没机会换账号）。
		public static bool LoginAutoEnabled => false;

		public static bool LoginSelectionEnabled => true;

		public static string LauncherUrl => _options.LauncherUrl;

		public static string PrepayUrl => _options.PrepayUrl;

		public static void InitFromEditor()
		{
			Reset();
		}

		public static void InitFromMobile()
		{
			Reset();
			StartFromMobile = true;
			StartFromLauncher = !string.IsNullOrEmpty(_options.LauncherUrl);
		}

		public static void ParseServerParameter()
		{
			RequestStartLocalServer();
			string path = Application.persistentDataPath + "/UrlParameter";
			if (!File.Exists(path))
			{
				// 离线单机版：没有外部 UrlParameter 时写入本机离线服务端地址（127.0.0.1:8090），
				// 免去手机侧 adb 推送 / root；外部推过 UrlParameter（换服）仍以文件为准。
				try
				{
					Directory.CreateDirectory(Application.persistentDataPath);
					File.WriteAllText(path, OFFLINE_DEFAULT_WEB);
				}
				catch (System.Exception)
				{
				}
				if (!File.Exists(path))
				{
					return;
				}
			}
			using (StreamReader streamReader = File.OpenText(path))
			{
				string text = streamReader.ReadLine();
				if (text != null)
				{
					string[] args = text.Split(' ');
					new Parser().ParseArguments(args, _options);
				}
			}
		}

		public const int OFFLINE_SERVER_PORT = 8090;

		// 本地离线服务端口是否已就绪（NetworkInitiator 协程里轮询用）。
		public static bool LocalServerReady { get; private set; }

		private static float _nextLocalServerRetryAt;

		/// <summary>
		/// 离线单机版：用 Android 显式 Intent 拉起同包内离线服务端的前台 Service（:offline 进程）。
		/// 只负责「发起启动」，不等端口——绝不能阻塞 Unity 主线程（以前在这里 Sleep 轮询最多 90 秒，
		/// 手机锁屏 / 权限弹窗盖住应用时 Android 12+ 拒绝后台 startForegroundService，异常被吞后
		/// 主线程死等，Unity 约 30 秒后在 libunity.so 空指针崩掉，就是真机「点开黑屏」）。
		/// </summary>
		private static void RequestStartLocalServer()
		{
			try
			{
				AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
				if (activity == null)
				{
					return;
				}
				AndroidJavaObject context = activity.Call<AndroidJavaObject>("getApplicationContext", new object[0]);
				if (context == null)
				{
					context = activity;
				}
				// 注意：不做 getPackageInfo 存在性检查——Android 11+ 包可见性限制下跨包查询会 NameNotFound。
				// 服务端 Service 就在本 APK 同包内（独立 :offline 进程，见合并后的 AndroidManifest），
				// 所以包名直接用 getPackageName()；兼容旧分体包时仍可回落到固定包名。
				string serverPackage = null;
				try
				{
					serverPackage = context.Call<string>("getPackageName", new object[0]);
				}
				catch (System.Exception)
				{
				}
				if (string.IsNullOrEmpty(serverPackage))
				{
					serverPackage = OFFLINE_SERVER_PACKAGE;
				}
				AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent", new object[0]);
				intent.Call<AndroidJavaObject>("setClassName", new object[2] { serverPackage, OFFLINE_SERVER_SERVICE });
				AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION");
				int sdkInt = version.GetStatic<int>("SDK_INT");
				if (sdkInt >= 26)
				{
					context.Call<AndroidJavaObject>("startForegroundService", new object[1] { intent });
				}
				else
				{
					context.Call<AndroidJavaObject>("startService", new object[1] { intent });
				}
			}
			catch (System.Exception)
			{
			}
		}

		/// <summary>
		/// 离线单机版：非阻塞地询问本地服务是否就绪；没就绪时每 2 秒重发一次启动请求
		/// （回到前台后系统才允许启动前台 Service，所以锁屏/弹窗期间被拒的那次靠这里补上）。
		/// 调用方在协程里 yield 等待，别在 Unity 主线程上死循环。
		/// </summary>
		public static bool PollLocalServer()
		{
			if (LocalServerReady)
			{
				return true;
			}
			if (IsLocalPortOpen(OFFLINE_SERVER_PORT))
			{
				LocalServerReady = true;
				return true;
			}
			float now = Time.realtimeSinceStartup;
			if (now >= _nextLocalServerRetryAt)
			{
				_nextLocalServerRetryAt = now + 2f;
				RequestStartLocalServer();
			}
			return false;
		}

		private static bool IsLocalPortOpen(int port)
		{
			System.Net.Sockets.TcpClient tcpClient = null;
			try
			{
				tcpClient = new System.Net.Sockets.TcpClient();
				tcpClient.Connect("127.0.0.1", port);
				return tcpClient.Connected;
			}
			catch (System.Exception)
			{
				return false;
			}
			finally
			{
				if (tcpClient != null)
				{
					try
					{
						tcpClient.Close();
					}
					catch (System.Exception)
					{
					}
				}
			}
		}

		public static void WriteServerParameter(string webURL, string patchServer, string loginServer)
		{
			string path = Application.persistentDataPath + "/UrlParameter";
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(webURL))
			{
				stringBuilder.AppendFormat("--web {0} ", webURL);
			}
			if (!string.IsNullOrEmpty(patchServer))
			{
				stringBuilder.AppendFormat("--patch {0} ", patchServer);
			}
			if (!string.IsNullOrEmpty(loginServer))
			{
				stringBuilder.AppendFormat("--server {0} ", loginServer);
			}
			File.WriteAllText(path, stringBuilder.ToString());
		}

		public static void Show()
		{
			if (!string.IsNullOrEmpty(PatchServer) || !string.IsNullOrEmpty(LoginServer))
			{
				Log.Info("Game start info (patch: '{0}', server: '{1}', gtype: '{2}', prepay: '{3}')", PatchServer, LoginServer, GamePlatformType, PrepayUrl);
			}
		}

		private static void Reset()
		{
			_options = new GameStartOptions();
			StartFromWeb = false;
			StartFromStandalone = false;
			StartFromLauncher = false;
			StartFromMobile = false;
		}
	}
}
