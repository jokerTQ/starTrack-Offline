using Game.Core.Common;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Gui.Component.Battle.Score
{
	public class UIChallengeScore : MonoBehaviour
	{
		[SerializeField]
		private UIBounceNumber _bounceNumber;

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

		public void SetScore(int value)
		{
			_bounceNumber.From = value;
		}

		public void Play(int value)
		{
			if (_bounceNumber.From != value)
			{
				_bounceNumber.To = value;
				_bounceNumber.Play();
			}
		}

		public void Show()
		{
			if (SingletonBase<PlayerBattle>.Instance.Type == BattleType.Challenge)
			{
				Widget.alpha = 1f;
			}
		}

		public void Hide()
		{
			Widget.alpha = 0f;
		}

		private void Start()
		{
			_bounceNumber.From = 0;
			Hide();
		}
	}
}
