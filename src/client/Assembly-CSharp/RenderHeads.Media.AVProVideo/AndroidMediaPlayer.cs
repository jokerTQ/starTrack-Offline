using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	public class AndroidMediaPlayer : BaseMediaPlayer
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct Native
		{
			public enum AVPPluginEvent
			{
				Nop,
				PlayerSetup,
				PlayerUpdate,
				PlayerDestroy,
				ExtractFrame
			}

			[DllImport("AVProLocal")]
			public static extern IntPtr GetRenderEventFunc();

			[DllImport("AVProLocal")]
			public static extern int _GetWidth(int iPlayerIndex);

			[DllImport("AVProLocal")]
			public static extern int _GetHeight(int iPlayerIndex);

			[DllImport("AVProLocal")]
			public static extern int _GetTextureHandle(int iPlayerIndex);

			[DllImport("AVProLocal")]
			public static extern long _GetDuration(int iPlayerIndex);

			[DllImport("AVProLocal")]
			public static extern int _GetLastErrorCode(int iPlayerIndex);

			[DllImport("AVProLocal")]
			public static extern int _GetFrameCount(int iPlayerIndex);

			[DllImport("AVProLocal")]
			public static extern float _GetVideoDisplayRate(int iPlayerIndex);

			[DllImport("AVProLocal")]
			public static extern bool _CanPlay(int iPlayerIndex);
		}

		protected static AndroidJavaObject s_ActivityContext;

		protected static AndroidJavaObject s_Interface;

		protected static bool s_bInitialised;

		private static string s_Version = "Plug-in not yet initialised";

		protected AndroidJavaObject m_Video;

		private Texture2D m_Texture;

		private int m_TextureHandle;

		private bool m_UseFastOesPath;

		private float m_DurationMs;

		private int m_Width;

		private int m_Height;

		protected int m_iPlayerIndex = -1;

		private Android.VideoApi m_API;

		private bool m_HeadRotationEnabled;

		private bool m_FocusEnabled;

		private IntPtr m_Method_SetHeadRotation;

		private IntPtr m_Method_GetCurrentTimeMs;

		private IntPtr m_Method_GetSourceVideoFrameRate;

		private IntPtr m_Method_IsPlaying;

		private IntPtr m_Method_IsPaused;

		private IntPtr m_Method_IsFinished;

		private IntPtr m_Method_IsSeeking;

		private IntPtr m_Method_IsBuffering;

		private IntPtr m_Method_IsLooping;

		private IntPtr m_Method_HasVideo;

		private IntPtr m_Method_HasAudio;

		private IntPtr m_Method_SetFocusProps;

		private IntPtr m_Method_SetFocusEnabled;

		private IntPtr m_Method_SetFocusRotation;

		private jvalue[] m_Value0 = new jvalue[0];

		private jvalue[] m_Value1 = new jvalue[1];

		private jvalue[] m_Value2 = new jvalue[2];

		private jvalue[] m_Value4 = new jvalue[4];

		public AndroidMediaPlayer(bool useFastOesPath, bool showPosterFrame, Android.VideoApi api, bool enable360Audio, Audio360ChannelMode channelMode, bool preferSoftware)
		{
			m_API = api;
			m_Video = s_Interface.Call<AndroidJavaObject>("CreatePlayer", new object[5]
			{
				(int)m_API,
				useFastOesPath,
				enable360Audio,
				(int)channelMode,
				preferSoftware
			});
			if (m_Video != null)
			{
				m_Method_SetHeadRotation = AndroidJNIHelper.GetMethodID(m_Video.GetRawClass(), "SetHeadRotation", "(FFFF)V", isStatic: false);
				m_Method_SetFocusProps = AndroidJNIHelper.GetMethodID(m_Video.GetRawClass(), "SetFocusProps", "(FF)V", isStatic: false);
				m_Method_SetFocusEnabled = AndroidJNIHelper.GetMethodID(m_Video.GetRawClass(), "SetFocusEnabled", "(Z)V", isStatic: false);
				m_Method_SetFocusRotation = AndroidJNIHelper.GetMethodID(m_Video.GetRawClass(), "SetFocusRotation", "(FFFF)V", isStatic: false);
				m_Method_GetCurrentTimeMs = AndroidJNIHelper.GetMethodID(m_Video.GetRawClass(), "GetCurrentTimeMs", "()J", isStatic: false);
				m_Method_GetSourceVideoFrameRate = AndroidJNIHelper.GetMethodID(m_Video.GetRawClass(), "GetSourceVideoFrameRate", "()F", isStatic: false);
				m_Method_IsPlaying = AndroidJNIHelper.GetMethodID(m_Video.GetRawClass(), "IsPlaying", "()Z", isStatic: false);
				m_Method_IsPaused = AndroidJNIHelper.GetMethodID(m_Video.GetRawClass(), "IsPaused", "()Z", isStatic: false);
				m_Method_IsFinished = AndroidJNIHelper.GetMethodID(m_Video.GetRawClass(), "IsFinished", "()Z", isStatic: false);
				m_Method_IsSeeking = AndroidJNIHelper.GetMethodID(m_Video.GetRawClass(), "IsSeeking", "()Z", isStatic: false);
				m_Method_IsBuffering = AndroidJNIHelper.GetMethodID(m_Video.GetRawClass(), "IsBuffering", "()Z", isStatic: false);
				m_Method_IsLooping = AndroidJNIHelper.GetMethodID(m_Video.GetRawClass(), "IsLooping", "()Z", isStatic: false);
				m_Method_HasVideo = AndroidJNIHelper.GetMethodID(m_Video.GetRawClass(), "HasVideo", "()Z", isStatic: false);
				m_Method_HasAudio = AndroidJNIHelper.GetMethodID(m_Video.GetRawClass(), "HasAudio", "()Z", isStatic: false);
				m_iPlayerIndex = m_Video.Call<int>("GetPlayerIndex", new object[0]);
				Helper.LogInfo("Creating player " + m_iPlayerIndex);
				SetOptions(useFastOesPath, showPosterFrame);
				IssuePluginEvent(Native.AVPPluginEvent.PlayerSetup, m_iPlayerIndex);
			}
		}

		public static bool InitialisePlatform()
		{
			if (s_ActivityContext == null)
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				if (androidJavaClass != null)
				{
					s_ActivityContext = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				}
			}
			if (!s_bInitialised)
			{
				s_bInitialised = true;
				s_Interface = new AndroidJavaObject("com.RenderHeads.AVProVideo.AVProMobileVideo");
				if (s_Interface != null)
				{
					s_Version = s_Interface.Call<string>("GetPluginVersion", new object[0]);
					s_Interface.Call("SetContext", s_ActivityContext);
					Native.GetRenderEventFunc();
				}
				else
				{
					s_bInitialised = false;
				}
			}
			return s_bInitialised;
		}

		private static void IssuePluginEvent(Native.AVPPluginEvent type, int param)
		{
			int num = 0x5D5AC000 | ((int)type << 8);
			switch (type)
			{
			case Native.AVPPluginEvent.PlayerSetup:
			case Native.AVPPluginEvent.PlayerUpdate:
			case Native.AVPPluginEvent.PlayerDestroy:
			case Native.AVPPluginEvent.ExtractFrame:
				num |= param & 0xFF;
				break;
			}
			GL.IssuePluginEvent(num);
		}

		public void SetOptions(bool useFastOesPath, bool showPosterFrame)
		{
			m_UseFastOesPath = useFastOesPath;
			if (m_Video != null)
			{
				m_Video.Call("SetPlayerOptions", m_UseFastOesPath, showPosterFrame);
			}
		}

		public override long GetEstimatedTotalBandwidthUsed()
		{
			long result = -1L;
			if (s_Interface != null)
			{
				result = m_Video.Call<long>("GetEstimatedBandwidthUsed", new object[0]);
			}
			return result;
		}

		public override string GetVersion()
		{
			return s_Version;
		}

		public override bool OpenVideoFromFile(string path, long offset, string httpHeaderJson, uint sourceSamplerate = 0, uint sourceChannels = 0, int forceFileFormat = 0)
		{
			bool result = false;
			if (m_Video != null)
			{
				result = m_Video.Call<bool>("OpenVideoFromFile", new object[4] { path, offset, httpHeaderJson, forceFileFormat });
			}
			return result;
		}

		public override TimeRange[] GetSeekableTimeRanges()
		{
			float[] array = m_Video.Call<float[]>("GetSeekableTimeRange", new object[0]);
			TimeRange[] array2 = new TimeRange[1];
			array2[0].startTime = array[0];
			array2[0].duration = array[1] - array[0];
			return array2;
		}

		public override void CloseVideo()
		{
			if (m_Texture != null)
			{
				UnityEngine.Object.Destroy(m_Texture);
				m_Texture = null;
			}
			m_TextureHandle = 0;
			m_DurationMs = 0f;
			m_Width = 0;
			m_Height = 0;
			m_Video.Call("CloseVideo");
			base.CloseVideo();
		}

		public override void SetLooping(bool bLooping)
		{
			if (m_Video != null)
			{
				m_Video.Call("SetLooping", bLooping);
			}
		}

		public override bool IsLooping()
		{
			bool result = false;
			if (m_Video != null)
			{
				result = ((!(m_Method_IsLooping != IntPtr.Zero)) ? m_Video.Call<bool>("IsLooping", new object[0]) : AndroidJNI.CallBooleanMethod(m_Video.GetRawObject(), m_Method_IsLooping, m_Value0));
			}
			return result;
		}

		public override bool HasVideo()
		{
			bool result = false;
			if (m_Video != null)
			{
				result = ((!(m_Method_HasVideo != IntPtr.Zero)) ? m_Video.Call<bool>("HasVideo", new object[0]) : AndroidJNI.CallBooleanMethod(m_Video.GetRawObject(), m_Method_HasVideo, m_Value0));
			}
			return result;
		}

		public override bool HasAudio()
		{
			bool result = false;
			if (m_Video != null)
			{
				result = ((!(m_Method_HasAudio != IntPtr.Zero)) ? m_Video.Call<bool>("HasAudio", new object[0]) : AndroidJNI.CallBooleanMethod(m_Video.GetRawObject(), m_Method_HasAudio, m_Value0));
			}
			return result;
		}

		public override bool HasMetaData()
		{
			bool result = false;
			if (m_DurationMs > 0f)
			{
				result = true;
				if (HasVideo())
				{
					result = m_Width > 0 && m_Height > 0;
				}
			}
			return result;
		}

		public override bool CanPlay()
		{
			bool flag = false;
			return Native._CanPlay(m_iPlayerIndex);
		}

		public override void Play()
		{
			if (m_Video != null)
			{
				m_Video.Call("Play");
			}
		}

		public override void Pause()
		{
			if (m_Video != null)
			{
				m_Video.Call("Pause");
			}
		}

		public override void Stop()
		{
			if (m_Video != null)
			{
				m_Video.Call("Pause");
			}
		}

		public override void Rewind()
		{
			Seek(0f);
		}

		public override void Seek(float timeMs)
		{
			if (m_Video != null)
			{
				m_Video.Call("Seek", Mathf.FloorToInt(timeMs));
			}
		}

		public override void SeekFast(float timeMs)
		{
			if (m_Video != null)
			{
				m_Video.Call("SeekFast", Mathf.FloorToInt(timeMs));
			}
		}

		public override float GetCurrentTimeMs()
		{
			float result = 0f;
			if (m_Video != null)
			{
				result = ((!(m_Method_GetCurrentTimeMs != IntPtr.Zero)) ? ((float)m_Video.Call<long>("GetCurrentTimeMs", new object[0])) : ((float)AndroidJNI.CallLongMethod(m_Video.GetRawObject(), m_Method_GetCurrentTimeMs, m_Value0)));
			}
			return result;
		}

		public override void SetPlaybackRate(float rate)
		{
			if (m_Video != null)
			{
				m_Video.Call("SetPlaybackRate", rate);
			}
		}

		public override float GetPlaybackRate()
		{
			float result = 0f;
			if (m_Video != null)
			{
				result = m_Video.Call<float>("GetPlaybackRate", new object[0]);
			}
			return result;
		}

		public override void SetAudioHeadRotation(Quaternion q)
		{
			if (m_Video != null)
			{
				if (!m_HeadRotationEnabled)
				{
					m_Video.Call("SetPositionTrackingEnabled", true);
					m_HeadRotationEnabled = true;
				}
				if (m_Method_SetHeadRotation != IntPtr.Zero)
				{
					m_Value4[0].f = q.x;
					m_Value4[1].f = q.y;
					m_Value4[2].f = q.z;
					m_Value4[3].f = q.w;
					AndroidJNI.CallVoidMethod(m_Video.GetRawObject(), m_Method_SetHeadRotation, m_Value4);
				}
				else
				{
					m_Video.Call("SetHeadRotation", q.x, q.y, q.z, q.w);
				}
			}
		}

		public override void ResetAudioHeadRotation()
		{
			if (m_Video != null && m_HeadRotationEnabled)
			{
				m_Video.Call("SetPositionTrackingEnabled", false);
				m_HeadRotationEnabled = false;
			}
		}

		public override void SetAudioFocusEnabled(bool enabled)
		{
			if (m_Video != null && enabled != m_FocusEnabled)
			{
				if (m_Method_SetFocusEnabled != IntPtr.Zero)
				{
					m_Value1[0].z = enabled;
					AndroidJNI.CallVoidMethod(m_Video.GetRawObject(), m_Method_SetFocusEnabled, m_Value1);
				}
				else
				{
					m_Video.Call("SetFocusEnabled", enabled);
				}
				m_FocusEnabled = enabled;
			}
		}

		public override void SetAudioFocusProperties(float offFocusLevel, float widthDegrees)
		{
			if (m_Video != null && m_FocusEnabled)
			{
				if (m_Method_SetFocusProps != IntPtr.Zero)
				{
					m_Value2[0].f = offFocusLevel;
					m_Value2[1].f = widthDegrees;
					AndroidJNI.CallVoidMethod(m_Video.GetRawObject(), m_Method_SetFocusProps, m_Value2);
				}
				else
				{
					m_Video.Call("SetFocusProps", offFocusLevel, widthDegrees);
				}
			}
		}

		public override void SetAudioFocusRotation(Quaternion q)
		{
			if (m_Video != null && m_FocusEnabled)
			{
				if (m_Method_SetFocusRotation != IntPtr.Zero)
				{
					m_Value4[0].f = q.x;
					m_Value4[1].f = q.y;
					m_Value4[2].f = q.z;
					m_Value4[3].f = q.w;
					AndroidJNI.CallVoidMethod(m_Video.GetRawObject(), m_Method_SetFocusRotation, m_Value4);
				}
				else
				{
					m_Video.Call("SetFocusRotation", q.x, q.y, q.z, q.w);
				}
			}
		}

		public override void ResetAudioFocus()
		{
			if (m_Video != null)
			{
				if (m_Method_SetFocusProps != IntPtr.Zero && m_Method_SetFocusEnabled != IntPtr.Zero && m_Method_SetFocusRotation != IntPtr.Zero)
				{
					m_Value2[0].f = 0f;
					m_Value2[1].f = 90f;
					AndroidJNI.CallVoidMethod(m_Video.GetRawObject(), m_Method_SetFocusProps, m_Value2);
					m_Value1[0].z = false;
					AndroidJNI.CallVoidMethod(m_Video.GetRawObject(), m_Method_SetFocusEnabled, m_Value1);
					m_Value4[0].f = 0f;
					m_Value4[1].f = 0f;
					m_Value4[2].f = 0f;
					m_Value4[3].f = 1f;
					AndroidJNI.CallVoidMethod(m_Video.GetRawObject(), m_Method_SetFocusRotation, m_Value4);
				}
				else
				{
					m_Video.Call("SetFocusProps", 0f, 90f);
					m_Video.Call("SetFocusEnabled", false);
					m_Video.Call("SetFocusRotation", 0f, 0f, 0f, 1f);
				}
			}
		}

		public override float GetDurationMs()
		{
			return m_DurationMs;
		}

		public override int GetVideoWidth()
		{
			return m_Width;
		}

		public override int GetVideoHeight()
		{
			return m_Height;
		}

		public override float GetVideoFrameRate()
		{
			float result = 0f;
			if (m_Video != null)
			{
				result = ((!(m_Method_GetSourceVideoFrameRate != IntPtr.Zero)) ? m_Video.Call<float>("GetSourceVideoFrameRate", new object[0]) : AndroidJNI.CallFloatMethod(m_Video.GetRawObject(), m_Method_GetSourceVideoFrameRate, m_Value0));
			}
			return result;
		}

		public override float GetBufferingProgress()
		{
			float result = 0f;
			if (m_Video != null)
			{
				result = m_Video.Call<float>("GetBufferingProgressPercent", new object[0]) * 0.01f;
			}
			return result;
		}

		public override float GetVideoDisplayRate()
		{
			float num = 0f;
			return Native._GetVideoDisplayRate(m_iPlayerIndex);
		}

		public override bool IsSeeking()
		{
			bool result = false;
			if (m_Video != null)
			{
				result = ((!(m_Method_IsSeeking != IntPtr.Zero)) ? m_Video.Call<bool>("IsSeeking", new object[0]) : AndroidJNI.CallBooleanMethod(m_Video.GetRawObject(), m_Method_IsSeeking, m_Value0));
			}
			return result;
		}

		public override bool IsPlaying()
		{
			bool result = false;
			if (m_Video != null)
			{
				result = ((!(m_Method_IsPlaying != IntPtr.Zero)) ? m_Video.Call<bool>("IsPlaying", new object[0]) : AndroidJNI.CallBooleanMethod(m_Video.GetRawObject(), m_Method_IsPlaying, m_Value0));
			}
			return result;
		}

		public override bool IsPaused()
		{
			bool result = false;
			if (m_Video != null)
			{
				result = ((!(m_Method_IsPaused != IntPtr.Zero)) ? m_Video.Call<bool>("IsPaused", new object[0]) : AndroidJNI.CallBooleanMethod(m_Video.GetRawObject(), m_Method_IsPaused, m_Value0));
			}
			return result;
		}

		public override bool IsFinished()
		{
			bool result = false;
			if (m_Video != null)
			{
				result = ((!(m_Method_IsFinished != IntPtr.Zero)) ? m_Video.Call<bool>("IsFinished", new object[0]) : AndroidJNI.CallBooleanMethod(m_Video.GetRawObject(), m_Method_IsFinished, m_Value0));
			}
			return result;
		}

		public override bool IsBuffering()
		{
			bool result = false;
			if (m_Video != null)
			{
				result = ((!(m_Method_IsBuffering != IntPtr.Zero)) ? m_Video.Call<bool>("IsBuffering", new object[0]) : AndroidJNI.CallBooleanMethod(m_Video.GetRawObject(), m_Method_IsBuffering, m_Value0));
			}
			return result;
		}

		public override Texture GetTexture(int index)
		{
			Texture result = null;
			if (GetTextureFrameCount() > 0)
			{
				result = m_Texture;
			}
			return result;
		}

		public override int GetTextureFrameCount()
		{
			int num = 0;
			return Native._GetFrameCount(m_iPlayerIndex);
		}

		public override bool RequiresVerticalFlip()
		{
			return false;
		}

		public override void MuteAudio(bool bMuted)
		{
			if (m_Video != null)
			{
				m_Video.Call("MuteAudio", bMuted);
			}
		}

		public override bool IsMuted()
		{
			bool result = false;
			if (m_Video != null)
			{
				result = m_Video.Call<bool>("IsMuted", new object[0]);
			}
			return result;
		}

		public override void SetVolume(float volume)
		{
			if (m_Video != null)
			{
				m_Video.Call("SetVolume", volume);
			}
		}

		public override float GetVolume()
		{
			float result = 0f;
			if (m_Video != null)
			{
				result = m_Video.Call<float>("GetVolume", new object[0]);
			}
			return result;
		}

		public override void SetBalance(float balance)
		{
			if (m_Video != null)
			{
				m_Video.Call("SetAudioPan", balance);
			}
		}

		public override float GetBalance()
		{
			float result = 0f;
			if (m_Video != null)
			{
				result = m_Video.Call<float>("GetAudioPan", new object[0]);
			}
			return result;
		}

		public override int GetAudioTrackCount()
		{
			int result = 0;
			if (m_Video != null)
			{
				result = m_Video.Call<int>("GetNumberAudioTracks", new object[0]);
			}
			return result;
		}

		public override int GetCurrentAudioTrack()
		{
			int result = 0;
			if (m_Video != null)
			{
				result = m_Video.Call<int>("GetCurrentAudioTrackIndex", new object[0]);
			}
			return result;
		}

		public override void SetAudioTrack(int index)
		{
			if (m_Video != null)
			{
				m_Video.Call("SetAudioTrack", index);
			}
		}

		public override string GetCurrentAudioTrackId()
		{
			return GetCurrentAudioTrack().ToString();
		}

		public override int GetCurrentAudioTrackBitrate()
		{
			return 0;
		}

		public override int GetVideoTrackCount()
		{
			int result = 0;
			if (m_Video != null && HasVideo())
			{
				result = 1;
			}
			return result;
		}

		public override int GetCurrentVideoTrack()
		{
			return 0;
		}

		public override void SetVideoTrack(int index)
		{
		}

		public override string GetCurrentVideoTrackId()
		{
			return string.Empty;
		}

		public override int GetCurrentVideoTrackBitrate()
		{
			return 0;
		}

		public override bool WaitForNextFrame(Camera dummyCamera, int previousFrameCount)
		{
			if (m_Video.Call<bool>("StartExtractFrame", new object[0]))
			{
				IssuePluginEvent(Native.AVPPluginEvent.ExtractFrame, m_iPlayerIndex);
				dummyCamera.Render();
				m_Video.Call("WaitForExtract");
				return previousFrameCount != GetTextureFrameCount();
			}
			return false;
		}

		public override long GetTextureTimeStamp()
		{
			long result = long.MinValue;
			if (m_Video != null)
			{
				result = m_Video.Call<long>("GetTextureTimeStamp", new object[0]);
			}
			return result;
		}

		public override void Render()
		{
			if (m_Video == null)
			{
				return;
			}
			if (m_UseFastOesPath)
			{
				GL.InvalidateState();
			}
			IssuePluginEvent(Native.AVPPluginEvent.PlayerUpdate, m_iPlayerIndex);
			if (m_UseFastOesPath)
			{
				GL.InvalidateState();
			}
			int num = -1;
			int num2 = -1;
			if (m_Texture != null)
			{
				num = Native._GetWidth(m_iPlayerIndex);
				num2 = Native._GetHeight(m_iPlayerIndex);
				if (num != m_Width || num2 != m_Height)
				{
					m_Texture = null;
					m_TextureHandle = 0;
				}
			}
			int num3 = Native._GetTextureHandle(m_iPlayerIndex);
			if (num3 == 0 || num3 == m_TextureHandle)
			{
				return;
			}
			if (num == -1 || num2 == -1)
			{
				num = Native._GetWidth(m_iPlayerIndex);
				num2 = Native._GetHeight(m_iPlayerIndex);
			}
			if (Mathf.Max(num, num2) > SystemInfo.maxTextureSize)
			{
				m_Width = num;
				m_Height = num2;
				m_TextureHandle = num3;
				Debug.LogError("[AVProVideo] Video dimensions larger than maxTextureSize");
			}
			else if (num > 0 && num2 > 0)
			{
				m_Width = num;
				m_Height = num2;
				m_TextureHandle = num3;
				switch (m_API)
				{
				case Android.VideoApi.MediaPlayer:
					_playerDescription = "MediaPlayer";
					break;
				case Android.VideoApi.ExoPlayer:
					_playerDescription = "ExoPlayer";
					break;
				default:
					_playerDescription = "UnknownPlayer";
					break;
				}
				Helper.LogInfo("Using playback path: " + _playerDescription + " (" + m_Width + "x" + m_Height + "@" + GetVideoFrameRate().ToString("F2") + ")");
				m_Texture = Texture2D.CreateExternalTexture(m_Width, m_Height, TextureFormat.RGBA32, mipmap: false, linear: false, new IntPtr(num3));
				if (m_Texture != null)
				{
					ApplyTextureProperties(m_Texture);
				}
				Helper.LogInfo("Texture ID: " + num3);
			}
		}

		protected override void ApplyTextureProperties(Texture texture)
		{
			if (!m_UseFastOesPath)
			{
				base.ApplyTextureProperties(texture);
			}
		}

		public override void OnEnable()
		{
			base.OnEnable();
			int num = Native._GetTextureHandle(m_iPlayerIndex);
			if (m_Texture != null && num > 0 && m_Texture.GetNativeTexturePtr() == IntPtr.Zero)
			{
				m_Texture.UpdateExternalTexture(new IntPtr(num));
			}
		}

		public override double GetCurrentDateTimeSecondsSince1970()
		{
			double result = 0.0;
			if (m_Video != null)
			{
				result = m_Video.Call<double>("GetCurrentAbsoluteTimestamp", new object[0]);
			}
			return result;
		}

		public override void Update()
		{
			if (m_Video != null)
			{
				_lastError = (ErrorCode)Native._GetLastErrorCode(m_iPlayerIndex);
			}
			UpdateSubtitles();
			if (Mathf.Approximately(m_DurationMs, 0f))
			{
				m_DurationMs = Native._GetDuration(m_iPlayerIndex);
			}
		}

		public override bool PlayerSupportsLinearColorSpace()
		{
			return false;
		}

		public override void Dispose()
		{
			IssuePluginEvent(Native.AVPPluginEvent.PlayerDestroy, m_iPlayerIndex);
			if (m_Video != null)
			{
				m_Video.Call("SetDeinitialiseFlagged");
				m_Video.Dispose();
				m_Video = null;
			}
			if (m_Texture != null)
			{
				UnityEngine.Object.Destroy(m_Texture);
				m_Texture = null;
			}
		}
	}
}
