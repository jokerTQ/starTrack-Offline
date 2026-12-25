using Game.Common;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleAvatarAdvancingMaterial : UIRoleBase
	{
		[SerializeField]
		private UISprite _spIcon;

		public override int Flag => 524288;

		protected override void OnSetData()
		{
			if (base.Data != null && base.Data.Role != null && (bool)_spIcon)
			{
				CommonUtil.SetAvatarAdvancingMaterialSprite(_spIcon, base.Data.Role.IsAvatarAdvancingMaterial);
			}
		}
	}
}
