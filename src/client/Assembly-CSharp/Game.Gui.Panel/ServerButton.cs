using Game.Design;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class ServerButton : MonoBehaviour
	{
		private const string BUSY_STATUS = "ui_server_status_red";

		private const string NORMAL_STATUS = "ui_server_status_green";

		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UISprite mStatus;

		private int mID;

		public int ServerID => mID;

		public void Init(int sID, string name)
		{
			mID = sID;
			mName = base.transform.FindChild("Label").gameObject.GetComponent<UILabel>();
			mStatus = base.transform.FindChild("Sprite_Status").gameObject.GetComponent<UISprite>();
			mName.text = name;
			mStatus.spriteName = ((!RTDesignUtil.SystemSwitcherForm.IsBusyServer(sID)) ? "ui_server_status_green" : "ui_server_status_red");
		}

		public void SetData(int sID, string name)
		{
			mID = sID;
			mName.text = name;
			mStatus.spriteName = ((!RTDesignUtil.SystemSwitcherForm.IsBusyServer(sID)) ? "ui_server_status_green" : "ui_server_status_red");
		}

		public void OnClick()
		{
		}
	}
}
