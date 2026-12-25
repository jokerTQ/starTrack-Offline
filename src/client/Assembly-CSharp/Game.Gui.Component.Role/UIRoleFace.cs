using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleFace : UIRoleBase
	{
		[SerializeField]
		private PortraitType _type;

		[SerializeField]
		private UISprite _portrait;

		public override int Flag => 16;

		public void SetRoleData(RoleData role)
		{
			if ((bool)_portrait)
			{
				if (role == null)
				{
					_portrait.spriteName = string.Empty;
				}
				else
				{
					AtlasUtil.LoadAtlas(GetPortraitId(role), _portrait);
				}
			}
		}

		protected override void OnSetData()
		{
			if ((bool)_portrait)
			{
				if (base.Data == null || base.Data.Role == null)
				{
					_portrait.spriteName = string.Empty;
				}
				else
				{
					AtlasUtil.LoadAtlas(GetPortraitId(base.Data.Role), _portrait);
				}
			}
		}

		private int GetPortraitId(RoleData role)
		{
			if (_type == PortraitType.P110)
			{
				return role.Portrait110;
			}
			return role.Portrait256;
		}
	}
}
