using Game.Core.Common;
using Game.Design;
using Game.Player.Dungeon;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Complete
{
	public class UIDungeonCompleteContents : MonoBehaviour
	{
		[SerializeField]
		private UILabel _uiDungeonName;

		[SerializeField]
		private UICompleteRecord _uiBgRecord;

		[SerializeField]
		private UICompletePenalty _uiBgPenalty;

		[SerializeField]
		private UICompleteRating _uiBgRating;

		[SerializeField]
		private UICompleteReward _uiBgReward;

		[SerializeField]
		private UIPlayTween _nextTween;

		[SerializeField]
		private UIButton _nextClick;

		public bool DungeonCompleteEnd { get; private set; }

		public bool GoToNext { get; private set; }

		public void PlayAdmission()
		{
			RewardHolder rewardHolder = SingletonBase<PlayerDungeon>.Instance.RewardHolder;
			if (rewardHolder.GameType == 1)
			{
				_uiBgRecord.PlayReport();
			}
			else if (rewardHolder.GameType == 2 || rewardHolder.GameType == 3)
			{
				_uiBgPenalty.PlayPenalty();
			}
		}

		public void PlayNext()
		{
			Log.Info("Play next btn tween");
			_nextTween.gameObject.SetActive(value: true);
			_nextTween.Play(forward: true);
			EventDelegate.Add(_nextClick.onClick, OnNextClick);
		}

		public void SetEnd()
		{
			DungeonCompleteEnd = true;
		}

		public void InitStatus()
		{
			DungeonCompleteEnd = false;
			int sectionId = SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo.SectionId;
			R_DesignDgnSectionRow row = RTDesignUtil.DungeonSectionForm.GetRow(sectionId);
			_uiDungeonName.text = row.SecName;
			RewardHolder rewardHolder = SingletonBase<PlayerDungeon>.Instance.RewardHolder;
			if (rewardHolder.GameType == 1)
			{
				_uiBgRecord.gameObject.SetActive(value: true);
				_uiBgPenalty.gameObject.SetActive(value: false);
				_uiBgRecord.ResultHolder = rewardHolder;
				_uiBgRecord.PlayEnd = _uiBgRating.PlayRating;
			}
			else if (rewardHolder.GameType == 2 || rewardHolder.GameType == 3)
			{
				_uiBgRecord.gameObject.SetActive(value: false);
				_uiBgPenalty.gameObject.SetActive(value: true);
				_uiBgPenalty.ResultHolder = rewardHolder;
				_uiBgPenalty.PlayEnd = _uiBgRating.PlayRating;
			}
			_uiBgRating.Rating = rewardHolder.Rank;
			_uiBgReward.GemGetStatus = rewardHolder.CashGetStatus;
			_uiBgReward.Exp = rewardHolder.AirshipXp;
			_uiBgReward.Bp = rewardHolder.BracerXp;
			_uiBgReward.CashCount = rewardHolder.CashCount;
			_uiBgReward.PlayEnd = PlayNext;
			_nextTween.gameObject.SetActive(value: false);
		}

		public void show()
		{
			base.gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			base.gameObject.SetActive(value: false);
		}

		private void OnNextClick()
		{
			GoToNext = true;
			EventDelegate.Remove(_nextClick.onClick, OnNextClick);
		}
	}
}
