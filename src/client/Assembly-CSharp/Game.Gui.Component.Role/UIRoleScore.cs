using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleScore : UIRoleBase
	{
		[SerializeField]
		private UILabel _label;

		public override int Flag => 8192;

		protected override void OnSetData()
		{
			if (base.Data != null && base.Data.Role != null && (bool)_label)
			{
				_label.text = base.Data.Role.GetRoleScore().ToString();
			}
		}
	}
}
