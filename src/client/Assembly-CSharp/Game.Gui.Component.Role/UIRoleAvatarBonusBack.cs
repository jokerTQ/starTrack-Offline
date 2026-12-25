using Game.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleAvatarBonusBack : UIRoleBase
	{
		[SerializeField]
		private UISprite _bonusBack;

		public override int Flag => 8;

		public void SetRoleData(RoleData role)
		{
			if ((bool)_bonusBack)
			{
				if (role == null)
				{
					_bonusBack.spriteName = string.Empty;
				}
				else
				{
					CommonUtil.SetAvatarBonusBack(_bonusBack, role.AvatarBonusRank);
				}
			}
		}

		protected override void OnSetData()
		{
			if ((bool)_bonusBack)
			{
				if (base.Data == null || base.Data.Role == null)
				{
					_bonusBack.spriteName = string.Empty;
				}
				else
				{
					CommonUtil.SetAvatarBonusBack(_bonusBack, base.Data.Role.AvatarBonusRank);
				}
			}
		}
	}
}
