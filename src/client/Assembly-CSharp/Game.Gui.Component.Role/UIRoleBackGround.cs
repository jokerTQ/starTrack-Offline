using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleBackGround : UIRoleBase
	{
		[SerializeField]
		private UILabel _lbSupDescription;

		[SerializeField]
		private UISprite _spriteHelperBackground;

		public override int Flag => 1;

		protected override void OnSetData()
		{
			if (base.Data == null || base.Data.Role == null)
			{
				SetSupDescriptionShow(isShow: true);
				SetHelperBackground(isShow: false);
			}
			else
			{
				SetHelperBackground(base.Data.Role.IsHelper);
				SetSupDescriptionShow(isShow: false);
			}
		}

		private void SetHelperBackground(bool isShow)
		{
			if (!(_spriteHelperBackground == null))
			{
				_spriteHelperBackground.alpha = ((!isShow) ? 0f : 1f);
			}
		}

		private void SetSupDescriptionShow(bool isShow)
		{
			if (!(_lbSupDescription == null))
			{
				_lbSupDescription.gameObject.SetGoActive(isShow);
			}
		}
	}
}
