using UnityEngine;

namespace Game.Gui.Component.Common
{
	public abstract class UIAlphaWindowBase : UIWindowBase
	{
		[SerializeField]
		private UIRect _rect;

		private UIRect Rect
		{
			get
			{
				if (!_rect)
				{
					_rect = GetComponent<UIRect>();
				}
				return _rect;
			}
		}

		public new void Hide(object obj = null)
		{
			if ((bool)Rect)
			{
				Rect.alpha = 0f;
			}
			OnHide(obj);
		}

		public new void Show(object obj = null)
		{
			if ((bool)Rect)
			{
				Rect.alpha = 1f;
			}
			OnShow(obj);
		}
	}
}
