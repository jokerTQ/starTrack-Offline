using Game.Common;
using UnityEngine;

namespace Game.Conf
{
	public sealed class ConfigGeneral : ScriptableObject
	{
		[SerializeField]
		private int _gamePlatformType;

		[SerializeField]
		private int _targetFrameRate;

		[SerializeField]
		private int _designForegroundParseRate;

		[SerializeField]
		private int _designBackgroundParseRate;

		[SerializeField]
		private string _defaultSystemMsg;

		public PlatformsType GamePlatformType
		{
			get
			{
				return (PlatformsType)_gamePlatformType;
			}
			set
			{
				_gamePlatformType = (int)value;
			}
		}

		public int TargetFrameRate
		{
			get
			{
				return _targetFrameRate;
			}
			set
			{
				_targetFrameRate = value;
			}
		}

		public int DesignForegroundParseRate
		{
			get
			{
				return _designForegroundParseRate;
			}
			set
			{
				_designForegroundParseRate = value;
			}
		}

		public int DesignBackgroundParseRate
		{
			get
			{
				return _designBackgroundParseRate;
			}
			set
			{
				_designBackgroundParseRate = value;
			}
		}

		public string DefaultSystemMsg
		{
			get
			{
				return _defaultSystemMsg;
			}
			set
			{
				_defaultSystemMsg = value;
			}
		}
	}
}
