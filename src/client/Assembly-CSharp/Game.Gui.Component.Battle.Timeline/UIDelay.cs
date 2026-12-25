using UnityEngine;

namespace Game.Gui.Component.Battle.Timeline
{
	public class UIDelay : MonoBehaviour
	{
		[SerializeField]
		private UISprite _arrow;

		[SerializeField]
		private UISprite _delay;

		[SerializeField]
		private UILabel _delayText;

		private UIWidget _widget;

		private Transform _target;

		private UICardBase _card;

		public string Text
		{
			get
			{
				return _delayText.text;
			}
			set
			{
				_delayText.text = value;
			}
		}

		public void SetInfo(UICardBase card)
		{
			_target = card.transform;
			Text = card.ViewDelay;
			_card = card;
			UpDataDepth();
		}

		public void Hide()
		{
			_target = null;
		}

		private void Awake()
		{
			_widget = GetComponent<UIWidget>();
		}

		private void Update()
		{
			Follow();
		}

		private void Follow()
		{
			if (!(_target == null))
			{
				if (base.transform.position != _target.position)
				{
					base.transform.position = _target.position;
				}
				if (!(_card == null) && _widget.depth != _card.HP.Depth)
				{
					UpDataDepth();
				}
			}
		}

		private void UpDataDepth()
		{
			_widget.alpha = _card.HP.Alpha;
			_widget.depth = _card.HP.Depth;
			_arrow.depth = _card.HP.GetDepth(1);
			_delay.depth = _card.HP.GetDepth(3);
			_delayText.depth = _card.HP.GetDepth(2);
		}
	}
}
