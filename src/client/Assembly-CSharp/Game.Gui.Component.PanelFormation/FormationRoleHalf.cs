using System;
using Game.Gui.Component.Common;
using Game.Player.Role;
using Game.Res;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.PanelFormation
{
	[Serializable]
	public class FormationRoleHalf : FormationRoleBase
	{
		public UISprite spChar;

		public UISprite spDragChar;

		public UILabel lbHpNumber;

		public UILabel lbEpNumber;

		public UILabel lbCpNumber;

		public UILabel lbLv;

		public UILabel lbSubLv;

		public UILabel lbAttrBonus;

		public RarityComponent rarityComponent;

		public GameObject objStatus;

		[NonSerialized]
		public ResAgent res;

		[NonSerialized]
		public bool showSupAdd;

		public override void SetRole(RoleData role)
		{
			base.Role = role;
			UIMoveItem component = base.gameObject.GetComponent<UIMoveItem>();
			if (component != null)
			{
				component.enabled = role != null;
			}
			if (role == null)
			{
				if (objStatus != null) objStatus.SetGoActive(bActive: false);
				if (spChar != null)
				{
					spChar.gameObject.SetGoActive(bActive: false);
					spChar.atlas = null;
				}
				if (spLocked != null) spLocked.gameObject.SetGoActive(bActive: false);
				if (lbAttrBonus != null)
				{
					lbAttrBonus.text = string.Empty;
				}
				return;
			}
			if (objStatus != null) objStatus.SetGoActive(bActive: true);
			if (spChar != null) spChar.gameObject.SetGoActive(bActive: true);
			if (spDragChar != null)
			{
				AtlasUtil.LoadAtlas(base.Role.Portrait110, spDragChar);
			}
			if (lbHpNumber != null) lbHpNumber.text = (base.Role.Hp + (showSupAdd ? base.Role.DummySupAddHp : 0)).ToString();
			if (lbEpNumber != null) lbEpNumber.text = (base.Role.Ep + (showSupAdd ? base.Role.DummySupAddEp : 0)).ToString();
			if (lbCpNumber != null) lbCpNumber.text = base.Role.Cp.ToString();
			if (lbLv != null) lbLv.text = role.level.ToString();
			if (lbSubLv != null)
			{
				lbSubLv.text = (lbLv != null) ? lbLv.text : role.level.ToString();
			}
			if (lbAttrBonus != null)
			{
				lbAttrBonus.text = base.Role.GetAttrBonusText();
			}
			if (rarityComponent != null)
			{
				rarityComponent.SetRarity(role);
			}
			if (spLocked != null) spLocked.gameObject.SetGoActive(base.Role.locked);
			if (spChar != null) AtlasUtil.LoadAtlas(base.Role.Portrait256, spChar);
		}
	}
}
