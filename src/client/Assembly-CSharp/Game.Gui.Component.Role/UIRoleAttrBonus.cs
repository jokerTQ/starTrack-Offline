using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleAttrBonus : UIRoleBase
	{
		[SerializeField]
		private UILabel _label;

		public override int Flag => 131072;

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
					_label.text = base.Data.Role.GetAttrBonusText();
				}
			}
		}
	}
}
