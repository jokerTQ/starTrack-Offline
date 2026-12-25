using Game.Gui.Component.Role;
using Game.Gui.UIBasse;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.PlayerInfo
{
	public class UIArenaPlayerSlot : UIAutoCreateItemBase
	{
		[SerializeField]
		private UIRoleIcon _uiRoleIcon;

		[SerializeField]
		private GameObject _roleLv;

		private UIArenaPlayerList _uiArenaPlayerList;

		protected override void ShowData(bool isUpdate)
		{
			_uiArenaPlayerList = uIStableListBase.GetComponent<UIArenaPlayerList>();
			RoleData ownRoleData = GetOwnRoleData();
			UIRoleData data = new UIRoleData(ownRoleData);
			_uiRoleIcon.SetData(data);
			_roleLv.gameObject.SetGoActive(bActive: true);
		}

		private RoleData GetOwnRoleData()
		{
			return _uiArenaPlayerList.GetRoleDataByIndex(slotIndex);
		}
	}
}
