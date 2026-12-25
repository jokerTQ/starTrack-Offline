using UnityEngine;

namespace Game.Gui.Component.Tips
{
	[RequireComponent(typeof(UIWidget))]
	public class UITips : MonoBehaviour
	{
		[SerializeField]
		private UILabel _label;

		private UIWidget _widget;

		private UIWidget Widget
		{
			get
			{
				if (!_widget)
				{
					_widget = GetComponent<UIWidget>();
				}
				return _widget;
			}
		}

		public void Show(TipsArgs args)
		{
			if (args != null)
			{
				_label.text = args.Text;
				base.transform.position = args.AnchorV3;
				Widget.alpha = 1f;
			}
		}

		public void Hide()
		{
			Widget.alpha = 0f;
		}
	}
}
