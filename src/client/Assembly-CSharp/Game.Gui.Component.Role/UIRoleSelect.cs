using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleSelect : UIRoleBase
	{
		[SerializeField]
		private UISprite _check;

		public override int Flag => 4096;

		protected override void OnSetData()
		{
			if (base.Data != null && base.Data.Role != null && (bool)_check)
			{
			}
		}
	}
}
