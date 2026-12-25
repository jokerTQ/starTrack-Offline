using Game.Gui.UIBasse;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIAutoTrainingItem : UIAutoCreateItemBase
	{
		[SerializeField]
		private UISprite _roleIcon;

		[SerializeField]
		private UILabel _rolelv;

		private UIAutoTrainingList _uiAutoTrainingList;

		private RoleData _roleData;

		private void Awake()
		{
			UIEventListener.Get(base.gameObject).onClick = RemoveRole;
		}

		protected override void ShowData(bool isUpdate)
		{
			_uiAutoTrainingList = uIStableListBase.GetComponent<UIAutoTrainingList>();
			UIEventListener.Get(base.gameObject).onClick = RemoveRole;
			_roleData = _uiAutoTrainingList.roleList[slotIndex];
			AtlasUtil.LoadAtlas(_roleData.Portrait110, _roleIcon);
			_rolelv.text = _roleData.level.ToString();
		}

		private void RemoveRole(GameObject go)
		{
			_uiAutoTrainingList.RemoveRole(_roleData);
		}
	}
}
