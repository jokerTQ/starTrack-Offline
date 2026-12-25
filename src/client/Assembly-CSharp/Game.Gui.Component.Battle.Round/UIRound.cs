using Game.Core.Common;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Gui.Component.Battle.Round
{
	public class UIRound : MonoBehaviour
	{
		[SerializeField]
		private UILabel _roundNum;

		private UIWidget _widget;

		private bool _enable;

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

		private bool Enable
		{
			get
			{
				return _enable;
			}
			set
			{
				_enable = value;
				if (SingletonBase<PlayerBattle>.Instance.ShowRemainedBattle && _enable)
				{
					Widget.alpha = 1f;
				}
				else
				{
					Widget.alpha = 0f;
				}
			}
		}

		public void Show()
		{
			Enable = true;
		}

		public void Hide()
		{
			Enable = false;
		}

		private void Start()
		{
			if ((bool)_roundNum)
			{
				_roundNum.text = $"{SingletonBase<PlayerBattle>.Instance.NowWave}/{SingletonBase<PlayerBattle>.Instance.MaxWave}";
			}
			Show();
		}
	}
}
