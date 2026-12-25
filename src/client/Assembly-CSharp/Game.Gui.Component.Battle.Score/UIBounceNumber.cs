using Game.Common.Tween;
using UnityEngine;

namespace Game.Gui.Component.Battle.Score
{
	public class UIBounceNumber : SimpleTweenerBase
	{
		[SerializeField]
		private int _from;

		[SerializeField]
		private int _to;

		[SerializeField]
		private UIPlayTween _tweener;

		private UILabel _label;

		protected int Gap => _to - _from;

		private UILabel Label
		{
			get
			{
				if (!_label)
				{
					_label = GetComponent<UILabel>();
				}
				return _label;
			}
		}

		public int From
		{
			get
			{
				return _from;
			}
			set
			{
				_from = value;
				Label.text = value.ToString();
			}
		}

		public int To
		{
			get
			{
				return _to;
			}
			set
			{
				_to = value;
			}
		}

		protected override void OnAwake()
		{
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnPlay()
		{
			_tweener.Play(forward: true);
		}

		protected override void OnTween(float amount)
		{
			int num = (int)((float)From + (float)Gap * amount);
			Label.text = num.ToString();
		}

		protected override void OnTweenFinish()
		{
			From = To;
		}
	}
}
