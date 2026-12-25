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
			TryStartLocalServer();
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

		/// <summary>
		/// 离线单机版：用 Android 显式 Intent 拉起离线服务端 App 的前台 Service（com.startrack.offline.server）。
		/// 没装服务端或系统拒绝时静默忽略——只是连不上 127.0.0.1 时照旧走原有报错流程。
		/// </summary>
		private static void TryStartLocalServer()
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
				// 冷启动时服务端 .NET 运行时初始化 + 首次从 APK 释放 patchroot 要 10~15 秒：
				// 等本地 HTTP 端口（127.0.0.1:8090）就绪再继续，否则客户端首个「获取服务器列表」
				// 请求会落空（弹窗「获取服务器列表失败」）。最多等 90 秒；服务已常驻时第 1 次就返回。
				for (int i = 0; i < 900; i++)
				{
					if (IsLocalPortOpen(8090))
					{
						return;
					}
					System.Threading.Thread.Sleep(100);
				}
			}
			catch (System.Exception)
			{
			}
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
