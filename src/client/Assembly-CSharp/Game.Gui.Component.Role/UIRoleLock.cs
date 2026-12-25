using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleLock : UIRoleBase
	{
		[SerializeField]
		private UISprite _lock;

		public override int Flag => 32;

		protected override void OnSetData()
		{
			if ((bool)_lock)
			{
				if (base.Data == null || base.Data.Role == null)
				{
					_lock.alpha = 0f;
				}
				else
				{
					_lock.alpha = (base.Data.Role.locked ? 1 : 0);
				}
			}
		}
	}
}
