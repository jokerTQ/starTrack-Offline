using UnityEngine;

namespace Game.Gui.Component.Marquee
{
	public class UIMarqueeLabel : MonoBehaviour
	{
		private UIWidget _widget;

		[SerializeField]
		private UILabel _label;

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

		private UILabel Label
		{
			get
			{
				if (!_label)
				{
					_label = GetComponentInChildren<UILabel>();
				}
				return _label;
			}
		}

		private Vector3 LabelWidth { get; set; }

		public float Alpha
		{
			get
			{
				return Widget.alpha;
			}
			set
			{
				Widget.alpha = value;
			}
		}

		public Vector3 StartPivot => base.transform.localPosition;

		public Vector3 EndPivot => StartPivot + LabelWidth;

		public void SetData(MarqueeData data)
		{
			Label.text = data.Text;
			Label.UpdateNGUIText();
			LabelWidth = new Vector3(Label.width, 0f, 0f);
		}
	}
}
