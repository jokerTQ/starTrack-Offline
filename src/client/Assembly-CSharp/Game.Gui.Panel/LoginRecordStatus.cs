using System;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class LoginRecordStatus
	{
		public const string KEY = "LoginStatusKey";

		public const int KEY_USE_RECORD = 0;

		public const int KEY_ACCOUNT = 1;

		public const int KEY_PASSWORD = 2;

		public const int KEY_SERVER = 3;

		public void SetStatus(LoginStatusData loginData)
		{
			string empty = string.Empty;
			int num = BoolToInt(loginData.useRecord);
			string text = empty;
			empty = text + num + "," + loginData.account + "," + loginData.password + "," + loginData.server;
			PlayerPrefs.SetString("LoginStatusKey", empty);
		}

		public LoginStatusData GetStatus()
		{
			string @string = PlayerPrefs.GetString("LoginStatusKey");
			string[] array = @string.Split(',');
			LoginStatusData loginStatusData = new LoginStatusData();
			loginStatusData.useRecord = false;
			if (array.Length > 1 && IntToBool(Convert.ToInt32(array[0])))
			{
				loginStatusData.useRecord = true;
				loginStatusData.account = array[1];
				loginStatusData.password = array[2];
				loginStatusData.server = array[3];
			}
			return loginStatusData;
		}

		public void RemoveReadQuestStatus()
		{
			PlayerPrefs.DeleteKey("LoginStatusKey");
		}

		private int BoolToInt(bool bo)
		{
			if (bo)
			{
				return 1;
			}
			return 0;
		}

		private bool IntToBool(int i)
		{
			if (i == 1)
			{
				return true;
			}
			return false;
		}
	}
}
