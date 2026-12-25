using System;
using Game.Common;
using Game.Gui.Component.Common;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.PanelFormation
{
	[Serializable]
	public class FormationRoleSub : FormationRoleBase
	{
		public UISprite spChar;

		public UILabel lbLv;

		public UISprite spCharAvatarBack;

		public GameObject ObjChar;

		public RarityComponent rarityComponent;

		private UIMoveItem _moveItem;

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
				ObjChar.SetGoActive(bActive: false);
				spLocked.gameObject.SetGoActive(bActive: false);
				return;
			}
			ObjChar.SetGoActive(bActive: true);
			AtlasUtil.LoadAtlas(base.Role.Portrait110, spChar);
			lbLv.text = role.level.ToString();
			spLocked.gameObject.SetGoActive(base.Role.locked);
			if (rarityComponent != null)
			{
				rarityComponent.SetRarity(role);
			}
			if (spCharAvatarBack != null)
			{
				CommonUtil.SetAvatarBonusBack(spCharAvatarBack, role.AvatarBonusRank);
			}
		}
	}
}
