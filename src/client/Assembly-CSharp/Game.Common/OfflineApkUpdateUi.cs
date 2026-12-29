using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using Defines;
using Game.Core.Common;
using Game.Gui.Panel;
using Newtonsoft.Json;
using TitanUtil;
using UnityEngine;

namespace Game.Common
{
	/// <summary>
	/// 离线版第二层 APK 增量更新的游戏内展示：启动后轮询本地宿主的 /apk-update/status，
	/// - 下载/合成阶段：在屏幕底部显示不抢焦点、不阻断操作的进度条；
	/// - 就绪阶段：使用游戏自带的 PanelSysMsg 确认框，确认后直接拉起宿主的 UpdateInstallActivity
	///   进入系统安装确认（覆盖安装，保留存档）。系统通知仍保留作为兜底入口。
	/// </summary>
	public sealed class OfflineApkUpdateUi : MonoBehaviour
	{
		private const string StatusUrl = "http://127.0.0.1:8090/apk-update/status";
		private const string InstallActivityClass = "com.startrack.offline.server.UpdateInstallActivity";
		private const string InstallSessionExtra = "session_id";

		private static OfflineApkUpdateUi _instance;

		private Thread _pollThread;
		private volatile StatusModel _latest;

		private bool _progressScheduled;
		private string _lastProgressDesc = string.Empty;
		private string _lastProgressTitle = string.Empty;

		private int _promptShownSession = -1;
		private string _lastErrorShown = string.Empty;

		// Android UI-thread only fields: the progress banner is a plain ViewGroup added on top of
		// the Unity Activity's content root (no Dialog/Window APIs, so it neither pauses nor blocks Unity).
		private AndroidJavaObject _progressHost;
		private AndroidJavaObject _progressRoot;
		private AndroidJavaObject _progressTitle;
		private AndroidJavaObject _progressDesc;
		private AndroidJavaObject _progressBar;

		public static void EnsureStarted()
		{
			if (Application.platform != RuntimePlatform.Android)
			{
				return;
			}
			if (_instance != null)
			{
				return;
			}
			if (BR.gameObject == null)
			{
				return;
			}
			_instance = BR.gameObject.AddComponent<OfflineApkUpdateUi>();
		}

		private void Start()
		{
			if (Application.platform != RuntimePlatform.Android)
			{
				return;
			}
			_pollThread = new Thread(PollLoop);
			_pollThread.IsBackground = true;
			_pollThread.Start();
		}

		private void OnDestroy()
		{
			if (_instance == this)
			{
				_instance = null;
			}
		}

		private void PollLoop()
		{
			while (true)
			{
				StatusModel model = FetchStatus();
				if (model != null)
				{
					_latest = model;
				}
				int sleepMs = 4000;
				StatusModel cur = _latest;
				if (cur != null && (cur.State == "checking" || cur.State == "downloading" || cur.State == "applying"))
				{
					sleepMs = 450;
				}
				try
				{
					Thread.Sleep(sleepMs);
				}
				catch (ThreadInterruptedException)
				{
					return;
				}
			}
		}

		private static StatusModel FetchStatus()
		{
			try
			{
				HttpWebRequest req = (HttpWebRequest)WebRequest.Create(StatusUrl);
				req.Method = "GET";
				req.Timeout = 1500;
				req.ReadWriteTimeout = 1500;
				req.KeepAlive = false;
				req.Proxy = null;
				using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
				using (Stream stream = resp.GetResponseStream())
				using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
				{
					if (resp.StatusCode != HttpStatusCode.OK)
					{
						return null;
					}
					return JsonConvert.DeserializeObject<StatusModel>(reader.ReadToEnd());
				}
			}
			catch (Exception)
			{
				return null;
			}
		}

		private void Update()
		{
			StatusModel s = _latest;
			if (s == null || string.IsNullOrEmpty(s.State) || s.State == "idle" || s.State == "checking" || s.State == "up_to_date")
			{
				HideProgressIfNeeded();
				return;
			}

			if (s.State == "downloading" || s.State == "applying")
			{
				ShowProgress(s);
				return;
			}

			HideProgressIfNeeded();

			if (s.State == "ready")
			{
				if (s.SessionId > 0 && s.CanInstall && s.SessionId != _promptShownSession)
				{
					_promptShownSession = s.SessionId;
					Debug.Log("[OfflineUpdate] launch ready prompt session=" + s.SessionId);
					StartInstallActivity(s.SessionId, true);
				}
				return;
			}

			if (s.State == "error")
			{
				TryShowActionableError(s.Message);
			}
		}

		// ---- non-blocking progress banner ---------------------------------------------------

		private void ShowProgress(StatusModel s)
		{
			string title = "星之轨迹 正在更新到 v" + (string.IsNullOrEmpty(s.VersionName) ? "新版本" : s.VersionName);
			string desc;
			if (s.State == "downloading")
			{
				desc = "增量包 " + FormatMb(s.DownloadedBytes) + " / " + FormatMb(s.PatchBytes) +
				       "（" + s.Percent + "%）";
			}
			else
			{
				desc = "正在合成安装包 " + s.Percent + "%（约 " + FormatMb(s.ApkBytes) + "）";
			}

			if (_progressScheduled && title == _lastProgressTitle && desc == _lastProgressDesc)
			{
				return;
			}
			_progressScheduled = true;
			_lastProgressTitle = title;
			_lastProgressDesc = desc;
			int percent = s.Percent;
			RunOnUiThread(delegate
			{
				ShowProgressOnUi(title, desc, percent);
			});
		}

		private void HideProgressIfNeeded()
		{
			if (!_progressScheduled)
			{
				return;
			}
			_progressScheduled = false;
			_lastProgressTitle = string.Empty;
			_lastProgressDesc = string.Empty;
			RunOnUiThread(delegate
			{
				HideProgressOnUi();
			});
		}

		private void ShowProgressOnUi(string title, string desc, int percent)
		{
			try
			{
				if (_progressRoot == null)
				{
					CreateProgressViewOnUi();
				}
				if (_progressRoot == null)
				{
					return;
				}
				if (_progressTitle != null)
				{
					_progressTitle.Call("setText", title);
				}
				if (_progressDesc != null)
				{
					_progressDesc.Call("setText", desc);
				}
				if (_progressBar != null)
				{
					_progressBar.Call("setProgress", percent);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[OfflineUpdate] show progress failed: " + ex.Message);
			}
		}

		private void HideProgressOnUi()
		{
			try
			{
				if (_progressHost != null && _progressRoot != null)
				{
					_progressHost.Call("removeView", _progressRoot);
				}
			}
			catch (Exception)
			{
				// the activity root may already be gone
			}
			_progressHost = null;
			_progressRoot = null;
			_progressTitle = null;
			_progressDesc = null;
			_progressBar = null;
		}

		private void CreateProgressViewOnUi()
		{
			AndroidJavaObject activity = CurrentActivity();
			if (activity == null)
			{
				return;
			}
			int contentId = new AndroidJavaClass("android.R$id").GetStatic<int>("content");
			AndroidJavaObject host = activity.Call<AndroidJavaObject>("findViewById", contentId);
			if (host == null)
			{
				return;
			}

			AndroidJavaObject root = new AndroidJavaObject("android.widget.FrameLayout", activity);
			root.Call("setClickable", false);
			root.Call("setFocusable", false);
			root.Call("setPadding", 36, 0, 36, 60);

			AndroidJavaObject card = new AndroidJavaObject("android.widget.LinearLayout", activity);
			card.Call("setOrientation", 1); // VERTICAL
			card.Call("setClickable", false);
			card.Call("setFocusable", false);
			AndroidJavaObject bg = new AndroidJavaObject("android.graphics.drawable.GradientDrawable");
			bg.Call("setColor", unchecked((int)0xF2181D28));
			bg.Call("setCornerRadius", 28f);
			bg.Call("setStroke", 2, unchecked((int)0x556F9CFF));
			card.Call("setBackgroundDrawable", bg);
			card.Call("setPadding", 44, 30, 44, 30);
			root.Call("addView", card, new AndroidJavaObject("android.widget.FrameLayout$LayoutParams", -1, -2));

			AndroidJavaObject title = new AndroidJavaObject("android.widget.TextView", activity);
			title.Call("setTextColor", unchecked((int)0xFFFFFFFF));
			title.Call("setTextSize", 17f);
			title.Call("setText", "星之轨迹 正在更新");
			card.Call("addView", title, new AndroidJavaObject("android.widget.LinearLayout$LayoutParams", -2, -2));

			AndroidJavaObject desc = new AndroidJavaObject("android.widget.TextView", activity);
			desc.Call("setTextColor", unchecked((int)0xFFD2DAE8));
			desc.Call("setTextSize", 13f);
			desc.Call("setText", "正在准备更新…");
			AndroidJavaObject descLp = new AndroidJavaObject("android.widget.LinearLayout$LayoutParams", -2, -2);
			descLp.Call("setMargins", 0, 8, 0, 12);
			card.Call("addView", desc, descLp);

			AndroidJavaObject bar = null;
			try
			{
				int style = new AndroidJavaClass("android.R$attr").GetStatic<int>("progressBarStyleHorizontal");
				bar = new AndroidJavaObject("android.widget.ProgressBar", activity, (object)null, style);
				bar.Call("setMax", 100);
				card.Call("addView", bar, new AndroidJavaObject("android.widget.LinearLayout$LayoutParams", -1, 24));
			}
			catch (Exception ex)
			{
				// Text percentage still works if the platform ProgressBar style cannot be inflated.
				Debug.LogWarning("[OfflineUpdate] progress bar unavailable: " + ex.Message);
				bar = null;
			}

			// Bottom-anchored, wrap-content height: only the banner strip is drawn; outside touches hit the game.
			host.Call("addView", root, new AndroidJavaObject("android.widget.FrameLayout$LayoutParams", -1, -2, 80));

			_progressHost = host;
			_progressRoot = root;
			_progressTitle = title;
			_progressDesc = desc;
			_progressBar = bar;
		}

		// ---- ready-to-install in-game dialog (host UpdateInstallActivity prompt mode) ---------

		private static void StartInstallActivity(int sessionId, bool promptOnly)
		{
			try
			{
				AndroidJavaObject activity = CurrentActivity();
				if (activity == null)
				{
					return;
				}
				AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent");
				string packageName = activity.Call<string>("getPackageName");
				intent.Call<AndroidJavaObject>("setClassName", packageName, InstallActivityClass);
				intent.Call<AndroidJavaObject>("putExtra", InstallSessionExtra, sessionId);
				if (promptOnly)
				{
					intent.Call<AndroidJavaObject>("putExtra", "prompt", true);
				}
				intent.Call<AndroidJavaObject>("addFlags", 0x10000000); // FLAG_ACTIVITY_NEW_TASK
				activity.Call("startActivity", intent);
			}
			catch (Exception ex)
			{
				Debug.LogError("[OfflineUpdate] start install activity failed: " + ex);
			}
		}

		// ---- one-time actionable errors (no incremental patch / storage / base mismatch) ----

		private void TryShowActionableError(string message)
		{
			if (string.IsNullOrEmpty(message) || message == _lastErrorShown)
			{
				return;
			}
			if (message.IndexOf("增量补丁", StringComparison.Ordinal) < 0 &&
			    message.IndexOf("存储空间不足", StringComparison.Ordinal) < 0 &&
			    message.IndexOf("补丁基线", StringComparison.Ordinal) < 0)
			{
				return;
			}
			PanelSysMsgUtil util = SingletonBase<PanelSysMsgUtil>.FInstanced;
			if (util == null || !util.IsPanelReady)
			{
				return;
			}
			_lastErrorShown = message;
			util.ShowConfirmMsg("版本更新提示\n" + message, (Action<UnitSettingOption[]>)null);
		}

		private static AndroidJavaObject CurrentActivity()
		{
			AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			return unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
		}

		private static void RunOnUiThread(AndroidJavaRunnable action)
		{
			AndroidJavaObject activity = CurrentActivity();
			if (activity != null)
			{
				activity.Call("runOnUiThread", action);
			}
		}

		private static string FormatMb(long bytes)
		{
			return (bytes / 1048576.0).ToString("0.0", CultureInfo.InvariantCulture) + " MB";
		}

		[Serializable]
		private sealed class StatusModel
		{
			[JsonProperty("state")]
			public string State { get; set; }

			[JsonProperty("installedVersionCode")]
			public int InstalledVersionCode { get; set; }

			[JsonProperty("installedVersionName")]
			public string InstalledVersionName { get; set; }

			[JsonProperty("versionCode")]
			public int VersionCode { get; set; }

			[JsonProperty("versionName")]
			public string VersionName { get; set; }

			[JsonProperty("tag")]
			public string Tag { get; set; }

			[JsonProperty("patchBytes")]
			public long PatchBytes { get; set; }

			[JsonProperty("downloadedBytes")]
			public long DownloadedBytes { get; set; }

			[JsonProperty("apkBytes")]
			public long ApkBytes { get; set; }

			[JsonProperty("percent")]
			public int Percent { get; set; }

			[JsonProperty("phasePercent")]
			public int PhasePercent { get; set; }

			[JsonProperty("message")]
			public string Message { get; set; }

			[JsonProperty("sessionId")]
			public int SessionId { get; set; }

			[JsonProperty("canInstall")]
			public bool CanInstall { get; set; }
		}
	}
}