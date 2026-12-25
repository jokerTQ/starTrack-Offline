using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	[AddComponentMenu("AVPro Video/Media Player", -100)]
	public class MediaPlayer : MonoBehaviour
	{
		[Serializable]
		public class Setup
		{
			public bool persistent;
		}

		public enum FileLocation
		{
			AbsolutePathOrURL,
			RelativeToProjectFolder,
			RelativeToStreamingAssetsFolder,
			RelativeToDataFolder,
			RelativeToPeristentDataFolder
		}

		[Serializable]
		public class PlatformOptions
		{
			public bool overridePath;

			public FileLocation pathLocation = FileLocation.RelativeToStreamingAssetsFolder;

			public string path;

			public virtual bool IsModified()
			{
				return overridePath;
			}
		}

		[Serializable]
		public class OptionsWindows : PlatformOptions
		{
			public Windows.VideoApi videoApi;

			public bool useHardwareDecoding = true;

			public bool useUnityAudio;

			public bool forceAudioResample = true;

			public bool useTextureMips;

			public bool hintAlphaChannel;

			public bool useLowLatency;

			public string forceAudioOutputDeviceName = string.Empty;

			public List<string> preferredFilters = new List<string>();

			public bool enableAudio360;

			public Audio360ChannelMode audio360ChannelMode;

			public override bool IsModified()
			{
				return base.IsModified() || !useHardwareDecoding || useTextureMips || hintAlphaChannel || useLowLatency || useUnityAudio || videoApi != 0 || !forceAudioResample || enableAudio360 || audio360ChannelMode != 0 || !string.IsNullOrEmpty(forceAudioOutputDeviceName) || preferredFilters.Count != 0;
			}
		}

		[Serializable]
		public class OptionsMacOSX : PlatformOptions
		{
			[Multiline]
			public string httpHeaderJson;

			public override bool IsModified()
			{
				return base.IsModified() || !string.IsNullOrEmpty(httpHeaderJson);
			}
		}

		[Serializable]
		public class OptionsIOS : PlatformOptions
		{
			public bool useYpCbCr420Textures = true;

			[Multiline]
			public string httpHeaderJson;

			public override bool IsModified()
			{
				return base.IsModified() || !string.IsNullOrEmpty(httpHeaderJson) || !useYpCbCr420Textures;
			}
		}

		[Serializable]
		public class OptionsTVOS : PlatformOptions
		{
			public bool useYpCbCr420Textures = true;

			[Multiline]
			public string httpHeaderJson;

			public override bool IsModified()
			{
				return base.IsModified() || !string.IsNullOrEmpty(httpHeaderJson) || !useYpCbCr420Textures;
			}
		}

		[Serializable]
		public class OptionsAndroid : PlatformOptions
		{
			public Android.VideoApi videoApi = Android.VideoApi.MediaPlayer;

			public bool useFastOesPath;

			public bool showPosterFrame;

			public bool enableAudio360;

			public Audio360ChannelMode audio360ChannelMode;

			public bool preferSoftwareDecoder;

			[Multiline]
			public string httpHeaderJson;

			[SerializeField]
			[Tooltip("Byte offset into the file where the media file is located.  This is useful when hiding or packing media files within another file.")]
			public int fileOffset;

			public override bool IsModified()
			{
				return base.IsModified() || fileOffset != 0 || useFastOesPath || showPosterFrame || videoApi != Android.VideoApi.MediaPlayer || !string.IsNullOrEmpty(httpHeaderJson) || enableAudio360 || audio360ChannelMode != 0 || preferSoftwareDecoder;
			}
		}

		[Serializable]
		public class OptionsWindowsPhone : PlatformOptions
		{
			public bool useHardwareDecoding = true;

			public bool useUnityAudio;

			public bool forceAudioResample = true;

			public bool useTextureMips;

			public bool useLowLatency;

			public override bool IsModified()
			{
				return base.IsModified() || !useHardwareDecoding || useTextureMips || useLowLatency || useUnityAudio || !forceAudioResample;
			}
		}

		[Serializable]
		public class OptionsWindowsUWP : PlatformOptions
		{
			public bool useHardwareDecoding = true;

			public bool useUnityAudio;

			public bool forceAudioResample = true;

			public bool useTextureMips;

			public bool useLowLatency;

			public override bool IsModified()
			{
				return base.IsModified() || !useHardwareDecoding || useTextureMips || useLowLatency || useUnityAudio || !forceAudioResample;
			}
		}

		[Serializable]
		public class OptionsWebGL : PlatformOptions
		{
		}

		[Serializable]
		public class OptionsPS4 : PlatformOptions
		{
		}

		public delegate void ProcessExtractedFrame(Texture2D extractedFrame);

		public FileLocation m_VideoLocation = FileLocation.RelativeToStreamingAssetsFolder;

		public string m_VideoPath;

		public bool m_AutoOpen = true;

		public bool m_AutoStart = true;

		public bool m_Loop;

		[Range(0f, 1f)]
		public float m_Volume = 1f;

		[Range(-1f, 1f)]
		[SerializeField]
		private float m_Balance;

		public bool m_Muted;

		[SerializeField]
		[Range(-4f, 4f)]
		public float m_PlaybackRate = 1f;

		public bool m_Resample;

		public Resampler.ResampleMode m_ResampleMode;

		[Range(3f, 10f)]
		public int m_ResampleBufferSize = 5;

		private Resampler m_Resampler;

		[SerializeField]
		private bool m_Persistent;

		[SerializeField]
		private VideoMapping m_videoMapping;

		public StereoPacking m_StereoPacking;

		public AlphaPacking m_AlphaPacking;

		public bool m_DisplayDebugStereoColorTint;

		public FilterMode m_FilterMode = FilterMode.Bilinear;

		public TextureWrapMode m_WrapMode = TextureWrapMode.Clamp;

		[Range(0f, 16f)]
		public int m_AnisoLevel;

		[SerializeField]
		private bool m_LoadSubtitles;

		[SerializeField]
		private FileLocation m_SubtitleLocation = FileLocation.RelativeToStreamingAssetsFolder;

		private FileLocation m_queueSubtitleLocation;

		[SerializeField]
		private string m_SubtitlePath;

		private string m_queueSubtitlePath;

		private Coroutine m_loadSubtitlesRoutine;

		[SerializeField]
		private Transform m_AudioHeadTransform;

		[SerializeField]
		private bool m_AudioFocusEnabled;

		[SerializeField]
		private Transform m_AudioFocusTransform;

		[SerializeField]
		[Range(40f, 120f)]
		private float m_AudioFocusWidthDegrees = 90f;

		[SerializeField]
		[Range(-24f, 0f)]
		private float m_AudioFocusOffLevelDB;

		[SerializeField]
		private MediaPlayerEvent m_events;

		[SerializeField]
		private FileFormat m_forceFileFormat;

		private IMediaControl m_Control;

		private IMediaProducer m_Texture;

		private IMediaInfo m_Info;

		private IMediaPlayer m_Player;

		private IMediaSubtitles m_Subtitles;

		private IDisposable m_Dispose;

		private bool m_VideoOpened;

		private bool m_AutoStartTriggered;

		private bool m_WasPlayingOnPause;

		private Coroutine _renderingCoroutine;

		private static bool s_GlobalStartup;

		private bool m_EventFired_ReadyToPlay;

		private bool m_EventFired_Started;

		private bool m_EventFired_FirstFrameReady;

		private bool m_EventFired_FinishedPlaying;

		private bool m_EventFired_MetaDataReady;

		private bool m_EventState_PlaybackStalled;

		private bool m_EventState_PlaybackBuffering;

		private bool m_EventState_PlaybackSeeking;

		private int m_EventState_PreviousWidth;

		private int m_EventState_PreviousHeight;

		private int m_previousSubtitleIndex = -1;

		private static Camera m_DummyCamera;

		private bool m_FinishedFrameOpenCheck;

		[SerializeField]
		private uint m_sourceSampleRate;

		[SerializeField]
		private uint m_sourceChannels;

		[SerializeField]
		private bool m_manuallySetAudioSourceProperties;

		[SerializeField]
		private OptionsWindows _optionsWindows = new OptionsWindows();

		[SerializeField]
		private OptionsMacOSX _optionsMacOSX = new OptionsMacOSX();

		[SerializeField]
		private OptionsIOS _optionsIOS = new OptionsIOS();

		[SerializeField]
		private OptionsTVOS _optionsTVOS = new OptionsTVOS();

		[SerializeField]
		private OptionsAndroid _optionsAndroid = new OptionsAndroid();

		[SerializeField]
		private OptionsWindowsPhone _optionsWindowsPhone = new OptionsWindowsPhone();

		[SerializeField]
		private OptionsWindowsUWP _optionsWindowsUWP = new OptionsWindowsUWP();

		[SerializeField]
		private OptionsWebGL _optionsWebGL = new OptionsWebGL();

		[SerializeField]
		private OptionsPS4 _optionsPS4 = new OptionsPS4();

		public Resampler FrameResampler => m_Resampler;

		public bool Persistent
		{
			get
			{
				return m_Persistent;
			}
			set
			{
				m_Persistent = value;
			}
		}

		public VideoMapping VideoLayoutMapping
		{
			get
			{
				return m_videoMapping;
			}
			set
			{
				m_videoMapping = value;
			}
		}

		public IMediaInfo Info => m_Info;

		public IMediaControl Control => m_Control;

		public IMediaPlayer Player => m_Player;

		public virtual IMediaProducer TextureProducer => m_Texture;

		public virtual IMediaSubtitles Subtitles => m_Subtitles;

		public MediaPlayerEvent Events
		{
			get
			{
				if (m_events == null)
				{
					m_events = new MediaPlayerEvent();
				}
				return m_events;
			}
		}

		public bool VideoOpened => m_VideoOpened;

		public Transform AudioHeadTransform
		{
			get
			{
				return m_AudioHeadTransform;
			}
			set
			{
				m_AudioHeadTransform = value;
			}
		}

		public bool AudioFocusEnabled
		{
			get
			{
				return m_AudioFocusEnabled;
			}
			set
			{
				m_AudioFocusEnabled = value;
			}
		}

		public float AudioFocusOffLevelDB
		{
			get
			{
				return m_AudioFocusOffLevelDB;
			}
			set
			{
				m_AudioFocusOffLevelDB = value;
			}
		}

		public float AudioFocusWidthDegrees
		{
			get
			{
				return m_AudioFocusWidthDegrees;
			}
			set
			{
				m_AudioFocusWidthDegrees = value;
			}
		}

		public Transform AudioFocusTransform
		{
			get
			{
				return m_AudioFocusTransform;
			}
			set
			{
				m_AudioFocusTransform = value;
			}
		}

		public OptionsWindows PlatformOptionsWindows => _optionsWindows;

		public OptionsMacOSX PlatformOptionsMacOSX => _optionsMacOSX;

		public OptionsIOS PlatformOptionsIOS => _optionsIOS;

		public OptionsTVOS PlatformOptionsTVOS => _optionsTVOS;

		public OptionsAndroid PlatformOptionsAndroid => _optionsAndroid;

		public OptionsWindowsPhone PlatformOptionsWindowsPhone => _optionsWindowsPhone;

		public OptionsWindowsUWP PlatformOptionsWindowsUWP => _optionsWindowsUWP;

		public OptionsWebGL PlatformOptionsWebGL => _optionsWebGL;

		public OptionsPS4 PlatformOptionsPS4 => _optionsPS4;

		public bool SubtitlesEnabled => m_LoadSubtitles;

		public string SubtitlePath => m_SubtitlePath;

		public FileLocation SubtitleLocation => m_SubtitleLocation;

		private void Awake()
		{
			if (m_Persistent)
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
		}

		protected void Initialise()
		{
			BaseMediaPlayer baseMediaPlayer = CreatePlatformMediaPlayer();
			if (baseMediaPlayer != null)
			{
				m_Control = baseMediaPlayer;
				m_Texture = baseMediaPlayer;
				m_Info = baseMediaPlayer;
				m_Player = baseMediaPlayer;
				m_Subtitles = baseMediaPlayer;
				m_Dispose = baseMediaPlayer;
				if (!s_GlobalStartup)
				{
					Helper.LogInfo(string.Format("Initialising AVPro Video (script v{0} plugin v{1}) on {2}/{3} on {4}", "1.8.9", baseMediaPlayer.GetVersion(), SystemInfo.graphicsDeviceName, SystemInfo.graphicsDeviceVersion, Application.platform));
					s_GlobalStartup = true;
				}
			}
		}

		private void Start()
		{
			if (m_Control == null)
			{
				Initialise();
			}
			if (m_Control == null)
			{
				return;
			}
			if (m_AutoOpen)
			{
				OpenVideoFromFile();
				if (m_LoadSubtitles && m_Subtitles != null && !string.IsNullOrEmpty(m_SubtitlePath))
				{
					EnableSubtitles(m_SubtitleLocation, m_SubtitlePath);
				}
			}
			StartRenderCoroutine();
		}

		public bool OpenVideoFromFile(FileLocation location, string path, bool autoPlay = true)
		{
			m_VideoLocation = location;
			m_VideoPath = path;
			m_AutoStart = autoPlay;
			if (m_Control == null)
			{
				Initialise();
			}
			return OpenVideoFromFile();
		}

		public bool OpenVideoFromBuffer(byte[] buffer, bool autoPlay = true)
		{
			m_VideoLocation = FileLocation.AbsolutePathOrURL;
			m_VideoPath = "buffer";
			m_AutoStart = autoPlay;
			if (m_Control == null)
			{
				Initialise();
			}
			return OpenVideoFromBufferInternal(buffer);
		}

		public bool StartOpenChunkedVideoFromBuffer(ulong length, bool autoPlay = true)
		{
			m_VideoLocation = FileLocation.AbsolutePathOrURL;
			m_VideoPath = "buffer";
			m_AutoStart = autoPlay;
			if (m_Control == null)
			{
				Initialise();
			}
			return StartOpenVideoFromBufferInternal(length);
		}

		public bool AddChunkToVideoBuffer(byte[] chunk, ulong offset, ulong chunkSize)
		{
			return AddChunkToBufferInternal(chunk, offset, chunkSize);
		}

		public bool EndOpenChunkedVideoFromBuffer()
		{
			return EndOpenVideoFromBufferInternal();
		}

		public bool EnableSubtitles(FileLocation fileLocation, string filePath)
		{
			bool result = false;
			if (m_Subtitles != null)
			{
				if (!string.IsNullOrEmpty(filePath))
				{
					string platformFilePath = GetPlatformFilePath(GetPlatform(), ref filePath, ref fileLocation);
					bool flag = true;
					if (platformFilePath.Contains("://"))
					{
						flag = false;
					}
					if (false && !File.Exists(platformFilePath))
					{
						Debug.LogError("[AVProVideo] Subtitle file not found: " + platformFilePath, this);
					}
					else
					{
						Helper.LogInfo("Opening subtitles " + platformFilePath, this);
						m_previousSubtitleIndex = -1;
						try
						{
							if (platformFilePath.Contains("://"))
							{
								if (m_loadSubtitlesRoutine != null)
								{
									StopCoroutine(m_loadSubtitlesRoutine);
									m_loadSubtitlesRoutine = null;
								}
								m_loadSubtitlesRoutine = StartCoroutine(LoadSubtitlesCoroutine(platformFilePath, fileLocation, filePath));
							}
							else
							{
								string data = File.ReadAllText(platformFilePath);
								if (m_Subtitles.LoadSubtitlesSRT(data))
								{
									m_SubtitleLocation = fileLocation;
									m_SubtitlePath = filePath;
									m_LoadSubtitles = false;
									result = true;
								}
								else
								{
									Debug.LogError("[AVProVideo] Failed to load subtitles" + platformFilePath, this);
								}
							}
						}
						catch (Exception exception)
						{
							Debug.LogError("[AVProVideo] Failed to load subtitles " + platformFilePath, this);
							Debug.LogException(exception, this);
						}
					}
				}
				else
				{
					Debug.LogError("[AVProVideo] No subtitle file path specified", this);
				}
			}
			else
			{
				m_queueSubtitleLocation = fileLocation;
				m_queueSubtitlePath = filePath;
			}
			return result;
		}

		private IEnumerator LoadSubtitlesCoroutine(string url, FileLocation fileLocation, string filePath)
		{
			WWW www = new WWW(url);
			yield return www;
			string subtitleData = string.Empty;
			if (string.IsNullOrEmpty(www.error))
			{
				subtitleData = www.text;
			}
			else
			{
				Debug.LogError("[AVProVideo] Error loading subtitles '" + www.error + "' from " + url);
			}
			if (m_Subtitles.LoadSubtitlesSRT(subtitleData))
			{
				m_SubtitleLocation = fileLocation;
				m_SubtitlePath = filePath;
				m_LoadSubtitles = false;
			}
			else
			{
				Debug.LogError("[AVProVideo] Failed to load subtitles" + url, this);
			}
			m_loadSubtitlesRoutine = null;
			www.Dispose();
		}

		public void DisableSubtitles()
		{
			if (m_loadSubtitlesRoutine != null)
			{
				StopCoroutine(m_loadSubtitlesRoutine);
				m_loadSubtitlesRoutine = null;
			}
			if (m_Subtitles != null)
			{
				m_previousSubtitleIndex = -1;
				m_LoadSubtitles = false;
				m_Subtitles.LoadSubtitlesSRT(string.Empty);
			}
			else
			{
				m_queueSubtitlePath = string.Empty;
			}
		}

		private bool OpenVideoFromBufferInternal(byte[] buffer)
		{
			bool result = false;
			if (m_Control != null)
			{
				CloseVideo();
				m_VideoOpened = true;
				m_AutoStartTriggered = !m_AutoStart;
				Helper.LogInfo("Opening buffer of length " + buffer.Length, this);
				if (!m_Control.OpenVideoFromBuffer(buffer))
				{
					Debug.LogError("[AVProVideo] Failed to open buffer", this);
					if (GetCurrentPlatformOptions() != PlatformOptionsWindows || PlatformOptionsWindows.videoApi != Windows.VideoApi.DirectShow)
					{
						Debug.LogError("[AVProVideo] Loading from buffer is currently only supported in Windows when using the DirectShow API");
					}
				}
				else
				{
					SetPlaybackOptions();
					result = true;
					StartRenderCoroutine();
				}
			}
			return result;
		}

		private bool StartOpenVideoFromBufferInternal(ulong length)
		{
			bool result = false;
			if (m_Control != null)
			{
				CloseVideo();
				m_VideoOpened = true;
				m_AutoStartTriggered = !m_AutoStart;
				Helper.LogInfo("Starting Opening buffer of length " + length, this);
				if (!m_Control.StartOpenVideoFromBuffer(length))
				{
					Debug.LogError("[AVProVideo] Failed to start open video from buffer", this);
					if (GetCurrentPlatformOptions() != PlatformOptionsWindows || PlatformOptionsWindows.videoApi != Windows.VideoApi.DirectShow)
					{
						Debug.LogError("[AVProVideo] Loading from buffer is currently only supported in Windows when using the DirectShow API");
					}
				}
				else
				{
					SetPlaybackOptions();
					result = true;
					StartRenderCoroutine();
				}
			}
			return result;
		}

		private bool AddChunkToBufferInternal(byte[] chunk, ulong offset, ulong chunkSize)
		{
			if (Control != null)
			{
				return Control.AddChunkToVideoBuffer(chunk, offset, chunkSize);
			}
			return false;
		}

		private bool EndOpenVideoFromBufferInternal()
		{
			if (Control != null)
			{
				return Control.EndOpenVideoFromBuffer();
			}
			return false;
		}

		private bool OpenVideoFromFile()
		{
			bool result = false;
			if (m_Control != null)
			{
				CloseVideo();
				m_VideoOpened = true;
				m_AutoStartTriggered = !m_AutoStart;
				m_FinishedFrameOpenCheck = true;
				long platformFileOffset = GetPlatformFileOffset();
				string platformFilePath = GetPlatformFilePath(GetPlatform(), ref m_VideoPath, ref m_VideoLocation);
				if (!string.IsNullOrEmpty(m_VideoPath))
				{
					string httpHeaderJson = null;
					bool flag = true;
					if (platformFilePath.Contains("://"))
					{
						flag = false;
						httpHeaderJson = GetPlatformHttpHeaderJson();
					}
					if (false && !File.Exists(platformFilePath))
					{
						Debug.LogError("[AVProVideo] File not found: " + platformFilePath, this);
					}
					else
					{
						Helper.LogInfo("Opening " + platformFilePath + " (offset " + platformFileOffset + ")", this);
						if (!m_Control.OpenVideoFromFile(platformFilePath, platformFileOffset, httpHeaderJson, m_manuallySetAudioSourceProperties ? m_sourceSampleRate : 0u, m_manuallySetAudioSourceProperties ? m_sourceChannels : 0u, (int)m_forceFileFormat))
						{
							Debug.LogError("[AVProVideo] Failed to open " + platformFilePath, this);
						}
						else
						{
							SetPlaybackOptions();
							result = true;
							StartRenderCoroutine();
						}
					}
				}
				else
				{
					Debug.LogError("[AVProVideo] No file path specified", this);
				}
			}
			return result;
		}

		private void SetPlaybackOptions()
		{
			if (m_Control != null)
			{
				m_Control.SetLooping(m_Loop);
				m_Control.SetPlaybackRate(m_PlaybackRate);
				m_Control.SetVolume(m_Volume);
				m_Control.SetBalance(m_Balance);
				m_Control.MuteAudio(m_Muted);
				m_Control.SetTextureProperties(m_FilterMode, m_WrapMode, m_AnisoLevel);
			}
		}

		public void CloseVideo()
		{
			if (m_Control != null)
			{
				if (m_events != null && m_VideoOpened)
				{
					m_events.Invoke(this, MediaPlayerEvent.EventType.Closing, ErrorCode.None);
				}
				m_AutoStartTriggered = false;
				m_VideoOpened = false;
				m_EventFired_MetaDataReady = false;
				m_EventFired_ReadyToPlay = false;
				m_EventFired_Started = false;
				m_EventFired_FirstFrameReady = false;
				m_EventFired_FinishedPlaying = false;
				m_EventState_PlaybackBuffering = false;
				m_EventState_PlaybackSeeking = false;
				m_EventState_PlaybackStalled = false;
				m_EventState_PreviousWidth = 0;
				m_EventState_PreviousHeight = 0;
				if (m_loadSubtitlesRoutine != null)
				{
					StopCoroutine(m_loadSubtitlesRoutine);
					m_loadSubtitlesRoutine = null;
				}
				m_previousSubtitleIndex = -1;
				m_Control.CloseVideo();
			}
			if (m_Resampler != null)
			{
				m_Resampler.Reset();
			}
			StopRenderCoroutine();
		}

		public void Play()
		{
			if (m_Control != null && m_Control.CanPlay())
			{
				m_Control.Play();
				m_EventFired_ReadyToPlay = true;
			}
			else
			{
				m_AutoStart = true;
			}
		}

		public void Pause()
		{
			if (m_Control != null && m_Control.IsPlaying())
			{
				m_Control.Pause();
			}
		}

		public void Stop()
		{
			if (m_Control != null)
			{
				m_Control.Stop();
			}
		}

		public void Rewind(bool pause)
		{
			if (m_Control != null)
			{
				if (pause)
				{
					Pause();
				}
				m_Control.Rewind();
			}
		}

		private void Update()
		{
			if (m_Control != null)
			{
				if (m_VideoOpened && m_AutoStart && !m_AutoStartTriggered && m_Control.CanPlay())
				{
					m_AutoStartTriggered = true;
					Play();
				}
				if (_renderingCoroutine == null && m_Control.CanPlay())
				{
					StartRenderCoroutine();
				}
				if (m_Subtitles != null && !string.IsNullOrEmpty(m_queueSubtitlePath))
				{
					EnableSubtitles(m_queueSubtitleLocation, m_queueSubtitlePath);
					m_queueSubtitlePath = string.Empty;
				}
				UpdateAudioHeadTransform();
				UpdateAudioFocus();
				m_Player.Update();
				UpdateErrors();
				UpdateEvents();
			}
		}

		private void LateUpdate()
		{
			if (m_Resample && m_Resampler == null)
			{
				m_Resampler = new Resampler(this, base.gameObject.name, m_ResampleBufferSize, m_ResampleMode);
			}
			if (m_Resampler != null)
			{
				m_Resampler.Update();
				m_Resampler.UpdateTimestamp();
			}
		}

		private void OnEnable()
		{
			if (m_Control != null && m_WasPlayingOnPause)
			{
				m_AutoStart = true;
				m_AutoStartTriggered = false;
				m_WasPlayingOnPause = false;
			}
			if (m_Player != null)
			{
				m_Player.OnEnable();
			}
			StartRenderCoroutine();
		}

		private void OnDisable()
		{
			if (m_Control != null && m_Control.IsPlaying())
			{
				m_WasPlayingOnPause = true;
				Pause();
			}
			StopRenderCoroutine();
		}

		private void OnDestroy()
		{
			CloseVideo();
			if (m_Dispose != null)
			{
				m_Dispose.Dispose();
				m_Dispose = null;
			}
			m_Control = null;
			m_Texture = null;
			m_Info = null;
			m_Player = null;
			if (m_Resampler != null)
			{
				m_Resampler.Release();
				m_Resampler = null;
			}
		}

		private void OnApplicationQuit()
		{
			if (!s_GlobalStartup)
			{
				return;
			}
			Helper.LogInfo("Shutdown");
			MediaPlayer[] array = Resources.FindObjectsOfTypeAll<MediaPlayer>();
			if (array != null && array.Length > 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i].CloseVideo();
				}
			}
			s_GlobalStartup = false;
		}

		private void StartRenderCoroutine()
		{
			if (_renderingCoroutine == null)
			{
				_renderingCoroutine = StartCoroutine(FinalRenderCapture());
			}
		}

		private void StopRenderCoroutine()
		{
			if (_renderingCoroutine != null)
			{
				StopCoroutine(_renderingCoroutine);
				_renderingCoroutine = null;
			}
		}

		private IEnumerator FinalRenderCapture()
		{
			YieldInstruction wait = new WaitForEndOfFrame();
			while (Application.isPlaying)
			{
				yield return wait;
				if (base.enabled && m_Player != null)
				{
					m_Player.Render();
				}
			}
		}

		public static Platform GetPlatform()
		{
			Platform platform = Platform.Unknown;
			return Platform.Android;
		}

		public PlatformOptions GetCurrentPlatformOptions()
		{
			PlatformOptions platformOptions = null;
			return _optionsAndroid;
		}

		public static string GetPath(FileLocation location)
		{
			string result = string.Empty;
			switch (location)
			{
			case FileLocation.RelativeToDataFolder:
				result = Application.dataPath;
				break;
			case FileLocation.RelativeToPeristentDataFolder:
				result = Application.persistentDataPath;
				break;
			case FileLocation.RelativeToProjectFolder:
			{
				string path = "..";
				result = Path.GetFullPath(Path.Combine(Application.dataPath, path));
				result = result.Replace('\\', '/');
				break;
			}
			case FileLocation.RelativeToStreamingAssetsFolder:
				result = Application.streamingAssetsPath;
				break;
			}
			return result;
		}

		public static string GetFilePath(string path, FileLocation location)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(path))
			{
				switch (location)
				{
				case FileLocation.AbsolutePathOrURL:
					result = path;
					break;
				case FileLocation.RelativeToProjectFolder:
				case FileLocation.RelativeToStreamingAssetsFolder:
				case FileLocation.RelativeToDataFolder:
				case FileLocation.RelativeToPeristentDataFolder:
					result = Path.Combine(GetPath(location), path);
					break;
				}
			}
			return result;
		}

		private long GetPlatformFileOffset()
		{
			long num = 0L;
			return _optionsAndroid.fileOffset;
		}

		private string GetPlatformHttpHeaderJson()
		{
			string text = null;
			text = _optionsAndroid.httpHeaderJson;
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Trim();
			}
			return text;
		}

		private string GetPlatformFilePath(Platform platform, ref string filePath, ref FileLocation fileLocation)
		{
			string empty = string.Empty;
			if (platform != Platform.Unknown)
			{
				PlatformOptions currentPlatformOptions = GetCurrentPlatformOptions();
				if (currentPlatformOptions != null && currentPlatformOptions.overridePath)
				{
					filePath = currentPlatformOptions.path;
					fileLocation = currentPlatformOptions.pathLocation;
				}
			}
			return GetFilePath(filePath, fileLocation);
		}

		public virtual BaseMediaPlayer CreatePlatformMediaPlayer()
		{
			BaseMediaPlayer baseMediaPlayer = null;
			if (AndroidMediaPlayer.InitialisePlatform())
			{
				baseMediaPlayer = new AndroidMediaPlayer(_optionsAndroid.useFastOesPath, _optionsAndroid.showPosterFrame, _optionsAndroid.videoApi, _optionsAndroid.enableAudio360, _optionsAndroid.audio360ChannelMode, _optionsAndroid.preferSoftwareDecoder);
			}
			if (baseMediaPlayer == null)
			{
				Debug.LogError($"[AVProVideo] Not supported on this platform {Application.platform} {SystemInfo.deviceModel} {SystemInfo.processorType} {SystemInfo.operatingSystem}.  Using null media player!");
				baseMediaPlayer = new NullMediaPlayer();
			}
			return baseMediaPlayer;
		}

		private bool ForceWaitForNewFrame(int lastFrameCount, float timeoutMs)
		{
			bool result = false;
			DateTime now = DateTime.Now;
			int num = 0;
			while (Control != null && (DateTime.Now - now).TotalMilliseconds < (double)timeoutMs)
			{
				m_Player.Update();
				if (lastFrameCount != TextureProducer.GetTextureFrameCount())
				{
					result = true;
					break;
				}
				num++;
			}
			m_Player.Render();
			return result;
		}

		private void UpdateAudioFocus()
		{
			m_Control.SetAudioFocusEnabled(m_AudioFocusEnabled);
			m_Control.SetAudioFocusProperties(m_AudioFocusOffLevelDB, m_AudioFocusWidthDegrees);
			m_Control.SetAudioFocusRotation((!(m_AudioFocusTransform == null)) ? m_AudioFocusTransform.rotation : Quaternion.identity);
		}

		private void UpdateAudioHeadTransform()
		{
			if (m_AudioHeadTransform != null)
			{
				m_Control.SetAudioHeadRotation(m_AudioHeadTransform.rotation);
			}
			else
			{
				m_Control.ResetAudioHeadRotation();
			}
		}

		private void UpdateErrors()
		{
			ErrorCode lastError = m_Control.GetLastError();
			if (lastError != 0)
			{
				Debug.LogError("[AVProVideo] Error: " + Helper.GetErrorMessage(lastError));
				if (m_events != null)
				{
					m_events.Invoke(this, MediaPlayerEvent.EventType.Error, lastError);
				}
			}
		}

		private void UpdateEvents()
		{
			if (m_events != null && m_Control != null)
			{
				m_FinishedFrameOpenCheck = false;
				if (FireEventIfPossible(MediaPlayerEvent.EventType.FinishedPlaying, m_EventFired_FinishedPlaying))
				{
					m_EventFired_FinishedPlaying = !m_FinishedFrameOpenCheck;
				}
				if (m_EventFired_Started && m_Control != null && !m_Control.IsPlaying() && !m_Control.IsSeeking())
				{
					m_EventFired_Started = false;
				}
				if (m_EventFired_FinishedPlaying && m_Control != null && m_Control.IsPlaying() && !m_Control.IsFinished())
				{
					m_EventFired_FinishedPlaying = false;
				}
				m_EventFired_MetaDataReady = FireEventIfPossible(MediaPlayerEvent.EventType.MetaDataReady, m_EventFired_MetaDataReady);
				m_EventFired_ReadyToPlay = FireEventIfPossible(MediaPlayerEvent.EventType.ReadyToPlay, m_EventFired_ReadyToPlay);
				m_EventFired_Started = FireEventIfPossible(MediaPlayerEvent.EventType.Started, m_EventFired_Started);
				m_EventFired_FirstFrameReady = FireEventIfPossible(MediaPlayerEvent.EventType.FirstFrameReady, m_EventFired_FirstFrameReady);
				if (FireEventIfPossible(MediaPlayerEvent.EventType.SubtitleChange, hasFired: false))
				{
					m_previousSubtitleIndex = m_Subtitles.GetSubtitleIndex();
				}
				if (FireEventIfPossible(MediaPlayerEvent.EventType.ResolutionChanged, hasFired: false))
				{
					m_EventState_PreviousWidth = m_Info.GetVideoWidth();
					m_EventState_PreviousHeight = m_Info.GetVideoHeight();
				}
				bool flag = m_Info.IsPlaybackStalled();
				if (flag != m_EventState_PlaybackStalled)
				{
					m_EventState_PlaybackStalled = flag;
					MediaPlayerEvent.EventType eventType = ((!m_EventState_PlaybackStalled) ? MediaPlayerEvent.EventType.Unstalled : MediaPlayerEvent.EventType.Stalled);
					FireEventIfPossible(eventType, hasFired: false);
				}
				bool flag2 = m_Control.IsSeeking();
				if (flag2 != m_EventState_PlaybackSeeking)
				{
					m_EventState_PlaybackSeeking = flag2;
					MediaPlayerEvent.EventType eventType2 = ((!m_EventState_PlaybackSeeking) ? MediaPlayerEvent.EventType.FinishedSeeking : MediaPlayerEvent.EventType.StartedSeeking);
					FireEventIfPossible(eventType2, hasFired: false);
				}
				bool flag3 = m_Control.IsBuffering();
				if (flag3 != m_EventState_PlaybackBuffering)
				{
					m_EventState_PlaybackBuffering = flag3;
					MediaPlayerEvent.EventType eventType3 = ((!m_EventState_PlaybackBuffering) ? MediaPlayerEvent.EventType.FinishedBuffering : MediaPlayerEvent.EventType.StartedBuffering);
					FireEventIfPossible(eventType3, hasFired: false);
				}
			}
		}

		private bool FireEventIfPossible(MediaPlayerEvent.EventType eventType, bool hasFired)
		{
			if (CanFireEvent(eventType, hasFired))
			{
				hasFired = true;
				m_events.Invoke(this, eventType, ErrorCode.None);
			}
			return hasFired;
		}

		private bool CanFireEvent(MediaPlayerEvent.EventType et, bool hasFired)
		{
			bool result = false;
			if (m_events != null && m_Control != null && !hasFired)
			{
				switch (et)
				{
				case MediaPlayerEvent.EventType.FinishedPlaying:
					result = !m_Control.IsLooping() && m_Control.CanPlay() && m_Control.IsFinished();
					break;
				case MediaPlayerEvent.EventType.MetaDataReady:
					result = m_Control.HasMetaData();
					break;
				case MediaPlayerEvent.EventType.FirstFrameReady:
					result = m_Texture != null && m_Control.CanPlay() && m_Texture.GetTextureFrameCount() > 0;
					break;
				case MediaPlayerEvent.EventType.ReadyToPlay:
					result = !m_Control.IsPlaying() && m_Control.CanPlay() && !m_AutoStart;
					break;
				case MediaPlayerEvent.EventType.Started:
					result = m_Control.IsPlaying();
					break;
				case MediaPlayerEvent.EventType.SubtitleChange:
					result = m_previousSubtitleIndex != m_Subtitles.GetSubtitleIndex();
					break;
				case MediaPlayerEvent.EventType.Stalled:
					result = m_Info.IsPlaybackStalled();
					break;
				case MediaPlayerEvent.EventType.Unstalled:
					result = !m_Info.IsPlaybackStalled();
					break;
				case MediaPlayerEvent.EventType.StartedSeeking:
					result = m_Control.IsSeeking();
					break;
				case MediaPlayerEvent.EventType.FinishedSeeking:
					result = !m_Control.IsSeeking();
					break;
				case MediaPlayerEvent.EventType.StartedBuffering:
					result = m_Control.IsBuffering();
					break;
				case MediaPlayerEvent.EventType.FinishedBuffering:
					result = !m_Control.IsBuffering();
					break;
				case MediaPlayerEvent.EventType.ResolutionChanged:
					result = m_Info != null && (m_EventState_PreviousWidth != m_Info.GetVideoWidth() || m_EventState_PreviousHeight != m_Info.GetVideoHeight());
					break;
				default:
					Debug.LogWarning("[AVProVideo] Unhandled event type");
					break;
				}
			}
			return result;
		}

		private void OnApplicationFocus(bool focusStatus)
		{
			if (focusStatus && m_Control != null && m_WasPlayingOnPause)
			{
				m_WasPlayingOnPause = false;
				m_Control.Play();
				Helper.LogInfo("OnApplicationFocus: playing video again");
			}
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (pauseStatus)
			{
				if (m_Control != null && m_Control.IsPlaying())
				{
					m_WasPlayingOnPause = true;
					m_Control.Pause();
					Helper.LogInfo("OnApplicationPause: pausing video");
				}
			}
			else
			{
				OnApplicationFocus(focusStatus: true);
			}
		}

		private static Camera GetDummyCamera()
		{
			if (m_DummyCamera == null)
			{
				GameObject gameObject = GameObject.Find("AVPro Video Dummy Camera");
				if (gameObject == null)
				{
					gameObject = new GameObject("AVPro Video Dummy Camera");
					gameObject.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSave;
					gameObject.SetActive(value: false);
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
					m_DummyCamera = gameObject.AddComponent<Camera>();
					m_DummyCamera.hideFlags = HideFlags.HideInInspector | HideFlags.DontSave;
					m_DummyCamera.cullingMask = 0;
					m_DummyCamera.clearFlags = CameraClearFlags.Nothing;
					m_DummyCamera.enabled = false;
				}
				else
				{
					m_DummyCamera = gameObject.GetComponent<Camera>();
				}
			}
			return m_DummyCamera;
		}

		private IEnumerator ExtractFrameCoroutine(Texture2D target, ProcessExtractedFrame callback, float timeSeconds = -1f, bool accurateSeek = true, int timeoutMs = 1000)
		{
			Texture2D result = target;
			Texture frame = null;
			if (m_Control != null)
			{
				if (timeSeconds >= 0f)
				{
					Pause();
					float seekTimeMs = timeSeconds * 1000f;
					if (TextureProducer.GetTexture() != null && m_Control.GetCurrentTimeMs() == seekTimeMs)
					{
						frame = TextureProducer.GetTexture();
					}
					else
					{
						int preSeekFrameCount = m_Texture.GetTextureFrameCount();
						if (accurateSeek)
						{
							m_Control.Seek(seekTimeMs);
						}
						else
						{
							m_Control.SeekFast(seekTimeMs);
						}
						if (!m_Control.WaitForNextFrame(GetDummyCamera(), preSeekFrameCount))
						{
							int currFc = TextureProducer.GetTextureFrameCount();
							int iterations = 0;
							int maxIterations = 50;
							while (currFc + 1 >= TextureProducer.GetTextureFrameCount() && iterations++ < maxIterations)
							{
								yield return null;
							}
						}
						frame = TextureProducer.GetTexture();
					}
				}
				else
				{
					frame = TextureProducer.GetTexture();
				}
			}
			if (frame != null)
			{
				result = Helper.GetReadableTexture(frame, TextureProducer.RequiresVerticalFlip(), Helper.GetOrientation(Info.GetTextureTransform()), target);
			}
			callback(result);
			yield return null;
		}

		public void ExtractFrameAsync(Texture2D target, ProcessExtractedFrame callback, float timeSeconds = -1f, bool accurateSeek = true, int timeoutMs = 1000)
		{
			StartCoroutine(ExtractFrameCoroutine(target, callback, timeSeconds, accurateSeek, timeoutMs));
		}

		public Texture2D ExtractFrame(Texture2D target, float timeSeconds = -1f, bool accurateSeek = true, int timeoutMs = 1000)
		{
			Texture2D result = target;
			Texture texture = ExtractFrame(timeSeconds, accurateSeek, timeoutMs);
			if (texture != null)
			{
				result = Helper.GetReadableTexture(texture, TextureProducer.RequiresVerticalFlip(), Helper.GetOrientation(Info.GetTextureTransform()), target);
			}
			return result;
		}

		private Texture ExtractFrame(float timeSeconds = -1f, bool accurateSeek = true, int timeoutMs = 1000)
		{
			Texture result = null;
			if (m_Control != null)
			{
				if (timeSeconds >= 0f)
				{
					Pause();
					float num = timeSeconds * 1000f;
					if (TextureProducer.GetTexture() != null && m_Control.GetCurrentTimeMs() == num)
					{
						result = TextureProducer.GetTexture();
					}
					else
					{
						int textureFrameCount = TextureProducer.GetTextureFrameCount();
						if (accurateSeek)
						{
							m_Control.Seek(num);
						}
						else
						{
							m_Control.SeekFast(num);
						}
						ForceWaitForNewFrame(textureFrameCount, timeoutMs);
						result = TextureProducer.GetTexture();
					}
				}
				else
				{
					result = TextureProducer.GetTexture();
				}
			}
			return result;
		}
	}
}
