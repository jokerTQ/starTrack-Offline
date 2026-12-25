using Game.Core.Common;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Res.Audio
{
	public class AudioRes : MonoBehaviour
	{
		[SerializeField]
		[NonEditableField]
		private AudioType _audioType;

		public AudioType AudioType
		{
			get
			{
				return _audioType;
			}
			set
			{
				_audioType = value;
			}
		}

		public AudioPlayCtrl PlayCtrl { get; private set; }

		private void Awake()
		{
			PlayCtrl = base.gameObject.GetOrAddComponent<AudioPlayCtrl>();
		}
	}
}
