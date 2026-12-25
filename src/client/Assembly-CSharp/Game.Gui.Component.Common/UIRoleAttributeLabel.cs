using System.Collections.Generic;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIRoleAttributeLabel : MonoBehaviour
	{
		[SerializeField]
		private RoleAttribute _attribute;

		[SerializeField]
		private UILabel _valueLabel;

		[SerializeField]
		private UILabel _modifyLabel;

		[SerializeField]
		private Color _modifyPositiveColor;

		[SerializeField]
		private Color _modifyNegativeColor;

		protected RoleAttribute Attribute => _attribute;

		protected UILabel Label
		{
			get
			{
				if (!_valueLabel)
				{
					_valueLabel = GetComponent<UILabel>();
				}
				return _valueLabel;
			}
		}

		protected UILabel ModifyLabel => _modifyLabel;

		protected Color ModifyPositiveColor => _modifyPositiveColor;

		protected Color ModifyNegativeColor => _modifyNegativeColor;

		public virtual void SetLabel(RoleData role)
		{
			if (role != null)
			{
				int num = (int)role.GetAttribute(Attribute);
				if ((bool)Label)
				{
					Label.text = num.ToString();
				}
			}
		}

		public virtual void SetLabel(string text)
		{
			if ((bool)Label)
			{
				Label.text = text;
			}
		}

		public virtual void SetModifyLabel(Dictionary<RoleAttribute, int> modifies)
		{
			if (modifies != null)
			{
				string text = string.Empty;
				Color color = Color.white;
				if (modifies.ContainsKey(Attribute))
				{
					int num = modifies[Attribute];
					text = string.Format("({0}{1})", (num <= 0) ? string.Empty : "+", num);
					color = ((num <= 0) ? ModifyNegativeColor : ModifyPositiveColor);
				}
				if ((bool)ModifyLabel)
				{
					ModifyLabel.color = color;
					ModifyLabel.text = text;
				}
			}
		}

		public virtual void SetModifyLabel(string text)
		{
			if ((bool)ModifyLabel)
			{
				ModifyLabel.text = text;
			}
		}
	}
}
