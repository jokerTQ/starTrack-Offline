using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleAttribute : UIRoleBase
	{
		[SerializeField]
		private AttributeType _type;

		[SerializeField]
		private UILabel _lable;

		public override int Flag => 16;

		protected override void OnSetData()
		{
			if (base.Data != null && base.Data.Role != null && (bool)_lable)
			{
				_lable.text = GetAttributeValue(base.Data.Role);
			}
		}

		private string GetAttributeValue(RoleData role)
		{
			if (_type == AttributeType.HP)
			{
				return (role.Hp + role.DummySupAddHp).ToString();
			}
			if (_type == AttributeType.EP)
			{
				return (role.Ep + role.DummySupAddEp).ToString();
			}
			return role.GetAttrBonusText();
		}
	}
}
