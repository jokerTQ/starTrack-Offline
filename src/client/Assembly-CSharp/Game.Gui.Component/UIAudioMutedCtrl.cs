using Game.Common;
using UnityEngine;

namespace Game.Gui.Component
{
	public class UIAudioMutedCtrl : UIButton
	{
		private bool _isMute;

		private UIToggle _toggle;

		private float _nextUpdate;

		private void Start()
		{
			_isMute = ClientPrefs.AUDIO_SETTING.AudioMuted;
			_toggle = GetComponent<UIToggle>();
			_toggle.Set(!_isMute);
		}

		private void Update()
		{
			if (Time.time >= _nextUpdate)
			{
				_nextUpdate = Time.time + 0.1f;
				MuteSwitch();
			}
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			MuteSwitch();
		}

		protected override void OnClick()
		{
			_isMute = !_isMute;
			ClientPrefs.AUDIO_SETTING.AudioMuted = _isMute;
			if (_toggle != null)
			{
				_toggle.Set(!_isMute);
			}
			ClientPrefs.AUDIO_SETTING.BgmMuted = _isMute;
			ClientPrefs.AUDIO_SETTING.SfxMuted = _isMute;
			ClientPrefs.AUDIO_SETTING.VoiceMuted = _isMute;
			ClientPrefs.AUDIO_SETTING.AmbientMuted = _isMute;
		}

		private void MuteSwitch()
		{
			if (ClientPrefs.AUDIO_SETTING.BgmMuted && ClientPrefs.AUDIO_SETTING.SfxMuted && ClientPrefs.AUDIO_SETTING.VoiceMuted)
			{
				ClientPrefs.AUDIO_SETTING.AudioMuted = true;
				_isMute = true;
			}
			else
			{
				ClientPrefs.AUDIO_SETTING.AudioMuted = false;
				_isMute = false;
			}
			if (_toggle != null && _toggle.value != !_isMute)
			{
				_toggle.Set(!_isMute);
			}
		}
	}
}
