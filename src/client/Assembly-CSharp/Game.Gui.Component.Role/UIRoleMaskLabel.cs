using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleMaskLabel : UIRoleBase
	{
		[SerializeField]
		private UILabel _label;

		public override int Flag => 512;

		public string Text
		{
			get
			{
				return (!_label) ? string.Empty : _label.text;
			}
			set
			{
				if ((bool)_label)
				{
					_label.text = value;
				}
			}
		}

		protected override void OnSetData()
		{
			if (base.Data != null && base.Data.Role != null && (bool)_label)
			{
			}
		}
	}
}
