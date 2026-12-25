using System;
using UnityEngine;

namespace Game.Gui.Component.Telegram
{
	public class UITelegramMemberItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel mLV;

		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UILabel mPSNID;

		[SerializeField]
		private UILabel mTime;

		public int index;

		public void SetInfo(uint lv, string name, string oid, uint time)
		{
			mLV.text = lv.ToString();
			mName.text = name;
			mPSNID.text = oid;
			mTime.text = $"{getLastTime(time)} 時前";
		}

		private string getLastTime(uint lasttime)
		{
			long num = ((long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds - lasttime) / 3600;
			if (num > 0)
			{
				return num.ToString();
			}
			return "1";
		}
	}
}
