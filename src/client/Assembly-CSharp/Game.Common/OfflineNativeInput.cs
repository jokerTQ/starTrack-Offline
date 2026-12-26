using System;
using UnityEngine;

namespace Game.Common
{
	/// <summary>
	/// 离线单机版：Android 原生单行输入对话框（系统 AlertDialog + EditText）。
	///
	/// 背景：Unity 4.x 的旧式 TouchScreenKeyboard（贴屏幕底部的无边框隐藏 EditText）在 Android 14+/16 上
	/// 不会自动弹输入法（mInputShown 一直 false），点账号 / 密码框时键盘出不来、也打不了字。
	/// 所以在 Android 上把 UIInput 的输入改成弹这个系统原生对话框，点「确定」后把文本写回 UIInput。
	///
	/// 实现要点：不挂 DialogInterface.OnClickListener（避开 AndroidJavaProxy 的签名匹配问题），
	/// 对话框只放一个「确定」按钮 + setCancelable(false)，Unity 主线程每帧轮询 dialog.isShowing()，
	/// 变 false 即视为已确认，再用 getText().toString() 取回文本。
	/// </summary>
	public static class OfflineNativeInput
	{
		private static object _owner;
		private static bool _requested;
		private static bool _ready;
		private static bool _finished;
		private static bool _failed;
		private static string _result = string.Empty;
		private static AndroidJavaObject _dialog;
		private static AndroidJavaObject _edit;

		/// <summary>当前正在为哪个 UIInput 弹输入框（没有则为 null）。</summary>
		public static object Owner
		{
			get { return _owner; }
		}

		private static void Reset()
		{
			_owner = null;
			_requested = false;
			_ready = false;
			_finished = false;
			_failed = false;
			_result = string.Empty;
			_dialog = null;
			_edit = null;
		}

		/// <summary>
		/// 弹出输入对话框。返回 false 表示没弹（非 Android 或已有对话框在显示中，调用方走原逻辑）。
		/// 结果由 <see cref="Poll"/> 轮询取回。
		/// </summary>
		public static bool Open(object owner, string title, string initialText, bool password)
		{
			if (Application.platform != RuntimePlatform.Android)
			{
				return false;
			}
			if (_requested && !_finished)
			{
				return true;
			}
			Reset();
			_owner = owner;
			_requested = true;
			try
			{
				AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
				if (activity == null)
				{
					Reset();
					return false;
				}
				activity.Call("runOnUiThread", new AndroidJavaRunnable(delegate
				{
					try
					{
						ShowDialog(activity, title, initialText, password);
						_ready = true;
					}
					catch (Exception e)
					{
						Debug.LogError("OfflineNativeInput.ShowDialog: " + e);
						_failed = true;
						_finished = true;
					}
				}));
				return true;
			}
			catch (Exception e)
			{
				Debug.LogError("OfflineNativeInput.Open: " + e);
				Reset();
				return false;
			}
		}

		// 运行在 Android 主线程（runOnUiThread 里）
		private static void ShowDialog(AndroidJavaObject activity, string title, string initialText, bool password)
		{
			AndroidJavaObject builder = new AndroidJavaObject("android.app.AlertDialog$Builder", activity);
			builder.Call<AndroidJavaObject>("setTitle", title);
			AndroidJavaObject edit = new AndroidJavaObject("android.widget.EditText", activity);
			edit.Call("setSingleLine", true);
			edit.Call("setTextSize", 18f);
			// TYPE_CLASS_TEXT(0x1)：普通输入加 NO_SUGGESTIONS(0x80000)；
			// 密码框用 TYPE_CLASS_TEXT | TYPE_TEXT_VARIATION_PASSWORD(0x80) = 0x81
			edit.Call("setInputType", password ? 0x00000081 : 0x00080001);
			if (!string.IsNullOrEmpty(initialText))
			{
				edit.Call("setText", initialText);
				edit.Call("setSelection", initialText.Length);
			}
			AndroidJavaObject frame = new AndroidJavaObject("android.widget.FrameLayout", activity);
			frame.Call("setPadding", 60, 36, 60, 8);
			AndroidJavaObject layoutParams = new AndroidJavaObject("android.widget.FrameLayout$LayoutParams", -1, -2);
			frame.Call("addView", edit, layoutParams);
			builder.Call<AndroidJavaObject>("setView", frame);
			builder.Call<AndroidJavaObject>("setPositiveButton", "确定", null);
			builder.Call<AndroidJavaObject>("setCancelable", false);
			AndroidJavaObject dialog = builder.Call<AndroidJavaObject>("create");
			dialog.Call("show");
			// 让输入框拿到焦点并自动弹出输入法（WindowManager.LayoutParams.SOFT_INPUT_STATE_ALWAYS_VISIBLE = 5）
			edit.Call<bool>("requestFocus");
			dialog.Call<AndroidJavaObject>("getWindow").Call("setSoftInputMode", 5);
			_edit = edit;
			_dialog = dialog;
		}

		/// <summary>
		/// Unity 主线程轮询：该 owner 的对话框是否已关闭并拿到结果。
		/// 返回 true 时 text/confirmed 有效（confirmed=false 表示对话框没弹出来，调用方不应改输入值）。
		/// </summary>
		public static bool Poll(object owner, out string text, out bool confirmed)
		{
			text = null;
			confirmed = false;
			if (!_requested || !ReferenceEquals(_owner, owner))
			{
				return false;
			}
			if (_failed)
			{
				Reset();
				return true;
			}
			if (!_failed)
			{
				if (!_ready)
				{
					return false; // 对话框还在 UI 线程排队创建
				}
				if (!_finished)
				{
					bool showing;
					try
					{
						showing = _dialog.Call<bool>("isShowing");
					}
					catch (Exception e)
					{
						Debug.LogError("OfflineNativeInput.Poll(isShowing): " + e);
						showing = false;
					}
					if (showing)
					{
						return false;
					}
					_finished = true;
					try
					{
						AndroidJavaObject editable = _edit.Call<AndroidJavaObject>("getText");
						_result = editable.Call<string>("toString");
					}
					catch (Exception e)
					{
						Debug.LogError("OfflineNativeInput.Poll(getText): " + e);
						_result = string.Empty;
					}
				}
			}
			text = _result ?? string.Empty;
			confirmed = true;
			Reset();
			return true;
		}
	}
}