using Game.Common;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleBehavior : UIRoleBase
	{
		[SerializeField]
		private UISprite _behavior;

		public override int Flag => 2;

		protected override void OnSetData()
		{
			if ((bool)_behavior)
			{
				if (base.Data == null || base.Data.Role == null)
				{
					_behavior.spriteName = string.Empty;
				}
				else
				{
					CommonUtil.SetRoleBehaviorSprite(_behavior, base.Data.Role.behavior);
				}
			}
		}
	}
}
