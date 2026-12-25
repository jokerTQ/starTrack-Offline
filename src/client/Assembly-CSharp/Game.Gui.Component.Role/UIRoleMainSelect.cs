using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleMainSelect : UIRoleBase
	{
		[SerializeField]
		private UISprite _check;

		public override int Flag => 2048;

		protected override void OnSetData()
		{
			if (base.Data != null && base.Data.Role != null && (bool)_check)
			{
			}
		}
	}
}
