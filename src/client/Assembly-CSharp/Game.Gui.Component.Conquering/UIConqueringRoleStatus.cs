using Game.Core.Common;
using Game.Gui.Component.Common.Bar;
using Game.Player.Conquering;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Conquering
{
	public class UIConqueringRoleStatus : MonoBehaviour
	{
		[SerializeField]
		private UIConqueringRoleInfo _roleInfo;

		[SerializeField]
		private UIBar _hpBar;

		[SerializeField]
		private UIBar _epBar;

		[SerializeField]
		private UIBar _cpBar;

		private RoleData _role;

		public void SetRole(RoleData role)
		{
			if (role != null)
			{
				_role = role;
				UpdateRole();
			}
		}

		private void UpdateRole()
		{
			int roleID = ((_role != null) ? _role.id : 0);
			int roleLevel = ((_role != null) ? _role.level : 0);
			_roleInfo.SetRoleInfo(roleID, roleLevel);
			PlayerConquering.ConqueringRoleStatus conqueringRoleStatus = ((_role == null || !SingletonBase<PlayerConquering>.Instance.RoleStatus.ContainsKey(_role.uid)) ? null : SingletonBase<PlayerConquering>.Instance.RoleStatus[_role.uid]);
			int num = ((_role != null) ? _role.MaxHp : 0);
			int num2 = conqueringRoleStatus?.hp ?? ((_role != null) ? _role.MaxHp : 0);
			if (num2 > num)
			{
				num2 = num;
			}
			_hpBar.Max = num;
			_hpBar.UpdateToValue(num2);
			int num3 = ((_role != null) ? _role.MaxEp : 0);
			int num4 = conqueringRoleStatus?.ep ?? ((_role != null) ? _role.MaxEp : 0);
			if (num4 > num3)
			{
				num4 = num3;
			}
			_epBar.Max = num3;
			_epBar.UpdateToValue(num4);
			int num5 = ((_role != null) ? _role.MaxCp : 0);
			int num6 = conqueringRoleStatus?.cp ?? ((_role == null) ? 0 : 0);
			if (num6 > num5)
			{
				num6 = num5;
			}
			_cpBar.Max = num5;
			_cpBar.UpdateToValue(num6);
		}
	}
}
