using Game.Res.Audio;
using UnityEngine;

namespace Game.Gui.Component.Common.LvExp
{
	public class UILvSound : MonoBehaviour
	{
		[SerializeField]
		private AudioClip _clip;

		[SerializeField]
		private Game.Res.Audio.AudioType _type = Game.Res.Audio.AudioType.Sfx;

		[SerializeField]
		private bool _loop;

		private AudioChannel _channel;

		public AudioClip Clip
		{
			get
			{
				return _clip;
			}
			set
			{
				_clip = value;
			}
		}

		public Game.Res.Audio.AudioType Type
		{
			get
			{
				return _type;
			}
			set
			{
				_type = value;
			}
		}

		public bool Loop
		{
			get
			{
				return _loop;
			}
			set
			{
				_loop = value;
			}
		}

		public void Play()
		{
			if (!(_clip == null) && !_channel && _loop)
			{
				_channel = BR.GAudioMgr.Play(_type, _clip, 0, _loop, 0f, 0f);
			}
		}

		public void Stop()
		{
			if ((bool)_channel)
			{
				_channel.Stop(0f);
				_channel = null;
			}
		}

		private void OnDestroy()
		{
			Stop();
		}
	}
}
