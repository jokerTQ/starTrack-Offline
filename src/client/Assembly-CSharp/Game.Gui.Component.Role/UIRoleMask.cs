using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleMask : UIRoleBase
	{
		[SerializeField]
		private UISprite _mask;

		public override int Flag => 256;

		protected override void OnSetData()
		{
			if (base.Data != null && base.Data.Role != null && (bool)_mask)
			{
			}
		}
	}
}
