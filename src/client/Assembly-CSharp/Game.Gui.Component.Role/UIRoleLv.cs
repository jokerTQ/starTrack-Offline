using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleLv : UIRoleBase
	{
		[SerializeField]
		private UILabel _label;

		public override int Flag => 128;

		protected override void OnSetData()
		{
			if ((bool)_label)
			{
				if (base.Data == null || base.Data.Role == null)
				{
					_label.text = string.Empty;
				}
				else
				{
					_label.text = base.Data.Role.level.ToString();
				}
			}
		}
	}
}
