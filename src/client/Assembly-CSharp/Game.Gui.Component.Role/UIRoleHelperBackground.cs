using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleHelperBackground : UIRoleBase
	{
		[SerializeField]
		private UISprite _spHelperBackGround;

		public override int Flag => 2097152;

		protected override void OnSetData()
		{
			if (!(_spHelperBackGround == null))
			{
				if (base.Data == null || base.Data.Role == null)
				{
					_spHelperBackGround.alpha = 0f;
				}
				else
				{
					_spHelperBackGround.alpha = ((!base.Data.Role.IsHelper) ? 0f : 1f);
				}
			}
		}
	}
}
