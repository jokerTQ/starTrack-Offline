using Defines;
using UnityEngine;

namespace Game.Scene
{
	public static class APKUserAgreeManager
	{
		public const string PPK_USER_ARGEEMENT = "Apk_User_Argeement";

		private static bool _isUserAgree;

		private static bool _hasChecked;

		public static bool IsUserAgree
		{
			get
			{
				if (!_hasChecked)
				{
					_hasChecked = true;
					if (CheckShowUserAgree())
					{
						_isUserAgree = PlayerPrefs.GetInt("Apk_User_Argeement") > 0;
					}
					else
					{
						_isUserAgree = true;
					}
				}
				return _isUserAgree;
			}
			set
			{
				_isUserAgree = value;
			}
		}

		private static bool CheckShowUserAgree()
		{
			switch (BR.Edition)
			{
			case E_Edition.CNAN:
			case E_Edition.CNIOS:
			case E_Edition.CNCH:
				return true;
			default:
				return false;
			}
		}

		public static void ClearInfoForLogin()
		{
			Debug.Log("APKManager::ClearInfoForLogin");
			PlayerPrefs.DeleteKey("Apk_User_Argeement");
			IsUserAgree = false;
		}

		public static void SetArgeementStatus(bool status)
		{
			if (CheckShowUserAgree())
			{
				int value = (status ? 1 : 0);
				PlayerPrefs.SetInt("Apk_User_Argeement", value);
				IsUserAgree = status;
			}
			else
			{
				IsUserAgree = true;
			}
		}
	}
}
