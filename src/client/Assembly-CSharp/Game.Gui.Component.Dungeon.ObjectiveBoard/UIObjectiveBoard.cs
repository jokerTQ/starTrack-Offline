using UnityEngine;

namespace Game.Gui.Component.Dungeon.ObjectiveBoard
{
	public class UIObjectiveBoard : MonoBehaviour
	{
		[SerializeField]
		private UILabel _mobCountTitle;

		[SerializeField]
		private UILabel _mobCount;

		[SerializeField]
		private UILabel _treasureCountTitle;

		[SerializeField]
		private UILabel _treasureCount;

		[SerializeField]
		private UILabel _questStatusTitle;

		[SerializeField]
		private UILabel _questStatus;

		private Color _completeColor = new Color(0.753f, 1f, 0.251f);

		private Color _processColor = new Color(0.565f, 0.847f, 1f);

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void SetMobCount(int current, int total)
		{
			if (total > 0)
			{
				_mobCount.text = $"{current} / {total}";
			}
			else
			{
				_mobCount.text = "--";
			}
			if (current < total)
			{
				_mobCountTitle.color = _processColor;
				_mobCount.color = _processColor;
			}
			else
			{
				_mobCountTitle.color = _completeColor;
				_mobCount.color = _completeColor;
			}
		}

		public void SetTreasureCount(int current, int total)
		{
			if (total > 0)
			{
				_treasureCount.text = $"{current} / {total}";
			}
			else
			{
				_treasureCount.text = "--";
			}
			if (current < total)
			{
				_treasureCountTitle.color = _processColor;
				_treasureCount.color = _processColor;
			}
			else
			{
				_treasureCountTitle.color = _completeColor;
				_treasureCount.color = _completeColor;
			}
		}

		public void SetEventStatus(string status, bool complete)
		{
			_questStatus.text = status;
			if (complete)
			{
				_questStatusTitle.color = _completeColor;
				_questStatus.color = _completeColor;
			}
			else
			{
				_questStatusTitle.color = _processColor;
				_questStatus.color = _processColor;
			}
		}
	}
}
