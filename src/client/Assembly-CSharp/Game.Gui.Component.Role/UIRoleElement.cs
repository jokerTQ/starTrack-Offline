using Game.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleElement : UIRoleBase
	{
		[SerializeField]
		private UISprite _element;

		public override int Flag => 8;

		public void SetRoleData(RoleData role)
		{
			if ((bool)_element)
			{
				if (role == null)
				{
					_element.spriteName = string.Empty;
				}
				else
				{
					CommonUtil.SetElementSprite(_element, role.Element);
				}
			}
		}

		protected override void OnSetData()
		{
			if ((bool)_element)
			{
				if (base.Data == null || base.Data.Role == null)
				{
					_element.spriteName = string.Empty;
				}
				else
				{
					CommonUtil.SetElementSprite(_element, base.Data.Role.Element);
				}
			}
		}
	}
}
