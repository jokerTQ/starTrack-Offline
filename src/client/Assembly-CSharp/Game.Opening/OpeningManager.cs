using Game.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using Game.Scene;
using RenderHeads.Media.AVProVideo;
using UnityEngine;

namespace Game.Opening
{
	public class OpeningManager : MonoBehaviour
	{
		[SerializeField]
		private MediaPlayer _mediaPlayer;

		[SerializeField]
		private GameObject _canvasObj;

		private PanelOpeningMovie _panelOpeningMovie;

		public static OpeningManager Instance { get; private set; }

		private void Awake()
		{
			Instance = this;
			base.gameObject.SetGoActive(bActive: false);
			SetAudioFromAudioSetting();
		}

		private void Update()
		{
			if (Input.GetKeyUp(KeyCode.Escape) || Input.GetKeyUp(KeyCode.Mouse0) || Input.GetKeyUp(KeyCode.Mouse1))
			{
				StopMedia();
			}
			if (_mediaPlayer != null && _mediaPlayer.Control.GetLastError() != 0)
			{
				Debug.LogWarning("MediaPlay Error , Skip Movie.");
				StopMedia();
			}
		}

		public void OnVideoEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode er)
		{
			if (et == MediaPlayerEvent.EventType.FinishedPlaying)
			{
				StopMedia();
			}
			if (et == MediaPlayerEvent.EventType.Started)
			{
				_canvasObj.SetGoActive(bActive: true);
			}
			if (et == MediaPlayerEvent.EventType.ReadyToPlay || et == MediaPlayerEvent.EventType.FirstFrameReady)
			{
				SetAudioFromAudioSetting();
			}
		}

		public void PlayMedia()
		{
			SetMaskActive(active: true);
			base.gameObject.SetGoActive(bActive: true);
			_mediaPlayer.Play();
		}

		public void StopMedia()
		{
			SetMaskActive(active: false);
			_mediaPlayer.Stop();
			SceneInit.MovieFinish = true;
			base.gameObject.SetGoActive(bActive: false);
		}

		private void SetMaskActive(bool active)
		{
			if (!_panelOpeningMovie)
			{
				PanelRes panel = BR.GCorePanelMgr.GetPanel("panel_opening_movie");
				if (panel != null)
				{
					_panelOpeningMovie = (PanelOpeningMovie)panel;
				}
			}
			if (_panelOpeningMovie == null)
			{
				Debug.LogError("取不到 _panelOpeningMovie");
			}
			else
			{
				_panelOpeningMovie.SetOpeningBgMaskActive(active);
			}
		}

		private void SetAudioFromAudioSetting()
		{
			Debug.Log("[Opening] 開頭動畫音量 volumn:" + ClientPrefs.AUDIO_SETTING.BgmVolume + "   muted:" + ClientPrefs.AUDIO_SETTING.BgmMuted);
			float volume = ClientPrefs.AUDIO_SETTING.BgmVolume;
			if (ClientPrefs.AUDIO_SETTING.BgmMuted)
			{
				volume = 0f;
			}
			_mediaPlayer.m_Volume = volume;
			if (_mediaPlayer.Control != null)
			{
				_mediaPlayer.Control.SetVolume(volume);
			}
		}
	}
}
