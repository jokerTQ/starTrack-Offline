using Game.Common;
using UnityEngine;

namespace Game.Notifier
{
	public class NotifierItem : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btnDetail;

		[SerializeField]
		private UIButton _btnRemove;

		[SerializeField]
		private UILabel _mainDesc;

		[SerializeField]
		private UILabel _subDesc;

		[SerializeField]
		private UISprite _icon;

		public int NotificationID { get; set; }

		public int ShortcutType { get; set; }

		public int ShortcutIntParam { get; set; }

		public string ShortcutStrParam { get; set; }

		public UIButton BtnDetail => _btnDetail;

		public UIButton BtnRemove => _btnRemove;

		public void SetMainDesc(int sysMsgID)
		{
			_mainDesc.gameObject.SetGoActive(bActive: true);
			_mainDesc.text = CommonUtil.GetText(sysMsgID);
		}

		public void SetSubDesc(int sysMsgID)
		{
			_subDesc.gameObject.SetGoActive(bActive: true);
			_subDesc.text = CommonUtil.GetText(sysMsgID);
		}

		public void SetIconName(string iconName)
		{
			_icon.gameObject.SetGoActive(bActive: true);
			_icon.spriteName = iconName;
		}
	}
}
