using Defines;
using UnityEngine;

namespace Game.Conf
{
	public sealed class ConfigVersion : ScriptableObject
	{
		[SerializeField]
		private string _version;

		[SerializeField]
		private int _versionCode;

		[SerializeField]
		private string _buildNumber;

		[SerializeField]
		private string _buildInfo;

		[SerializeField]
		private E_Edition _edition;

		[SerializeField]
		private E_Lang _lang;

		public string Version
		{
			get
			{
				return _version;
			}
			set
			{
				_version = value;
			}
		}

		public int VersionCode
		{
			get
			{
				return _versionCode;
			}
			set
			{
				_versionCode = value;
			}
		}

		public string BuildNumber
		{
			get
			{
				return _buildNumber;
			}
			set
			{
				_buildNumber = value;
			}
		}

		public string BuildInfo
		{
			get
			{
				return _buildInfo;
			}
			set
			{
				_buildInfo = value;
			}
		}

		public E_Edition Edition
		{
			get
			{
				return _edition;
			}
			set
			{
				_edition = value;
			}
		}

		public E_Lang Lang
		{
			get
			{
				return _lang;
			}
			set
			{
				_lang = value;
			}
		}
	}
}
