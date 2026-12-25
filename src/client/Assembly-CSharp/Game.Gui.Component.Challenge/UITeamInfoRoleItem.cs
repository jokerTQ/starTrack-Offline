using Game.Gui.Component.Common;
using Game.Gui.Component.Role;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Challenge
{
	public class UITeamInfoRoleItem : MonoBehaviour
	{
		public UILabel LbHpNumber;

		public UILabel LbEpNumber;

		public UILabel LbLvNumber;

		public UILabel LbAttrBonus;

		public UIRoleFace SpRoleFace;

		public UIRoleElement RoleElement;

		public RarityComponent Rarity;

		public GameObject ObjStatus;

		public int Index { get; set; }

		public RoleData Role { get; set; }

		public void SetData(RoleData role)
		{
			Role = role;
			if (Role != null)
			{
				ObjStatus.SetGoActive(bActive: true);
				if ((bool)LbHpNumber)
				{
					LbHpNumber.text = Role.MaxHp.ToString();
				}
				if ((bool)LbEpNumber)
				{
					LbEpNumber.text = Role.MaxEp.ToString();
				}
				if ((bool)LbLvNumber)
				{
					LbLvNumber.text = Role.level.ToString();
				}
				if ((bool)LbAttrBonus)
				{
					LbAttrBonus.text = Role.GetAttrBonusText();
				}
				if ((bool)SpRoleFace)
				{
					SpRoleFace.SetRoleData(Role);
				}
				if ((bool)RoleElement)
				{
					RoleElement.SetRoleData(Role);
				}
				if ((bool)Rarity)
				{
					Rarity.SetRarity(Role);
				}
			}
			else
			{
				ObjStatus.SetGoActive(bActive: false);
			}
		}
	}
}
