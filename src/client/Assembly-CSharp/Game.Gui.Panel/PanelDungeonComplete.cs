using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Dungeon.Complete;
using Game.Player.Dungeon;
using Game.Player.Friend;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelDungeonComplete : PanelBase
	{
		private enum WorkState
		{
			NONE,
			ACCOUNT,
			CONTENT,
			LOTTERY,
			FRIENDS,
			FINISH
		}

		[SerializeField]
		private UIPlayTween _playContents;

		[SerializeField]
		private UIDungeonCompleteContents _dungeonCompleteContents;

		[SerializeField]
		private UIDungeonCompleteLottery _dungeonCompleteLottery;

		[SerializeField]
		private UIDungeonCompleteFriend _dungeonCompleteFriend;

		[SerializeField]
		private GameObject _tweenTitle;

		private int _completeCount = 3;

		private bool _uesLottery;

		private WorkState nowState;

		public UIPanel uiPanel { get; private set; }

		public void PlayContents()
		{
			_tweenTitle.SetActive(value: true);
			_dungeonCompleteContents.gameObject.SetActive(value: true);
			_dungeonCompleteContents.InitStatus();
			_playContents.Play(forward: true);
		}

		public void PlayLottery()
		{
			if (!_uesLottery)
			{
				_dungeonCompleteLottery.gameObject.SetActive(value: true);
				_dungeonCompleteLottery.ResultHolder = SingletonBase<PlayerDungeon>.Instance.RewardHolder;
				_dungeonCompleteLottery.PlayGoIn();
			}
		}

		public void InviteFriend()
		{
			_dungeonCompleteFriend.gameObject.SetActive(value: true);
			_dungeonCompleteFriend.InitFriend();
			_dungeonCompleteFriend.PlayGoIn();
		}

		public bool CheckEnd_Content()
		{
			return _dungeonCompleteContents.DungeonCompleteEnd;
		}

		public bool CheckEnd_Lottery()
		{
			return _dungeonCompleteLottery.DungeonCompleteEnd;
		}

		public bool CheckEnd_Firends()
		{
			return _dungeonCompleteFriend.DungeonCompleteEnd;
		}

		protected override void OnPanelAwake()
		{
			uiPanel = GetComponent<UIPanel>();
		}

		protected override void OnPanelStart()
		{
		}

		private void Update()
		{
			switch (nowState)
			{
			case WorkState.ACCOUNT:
				if (_dungeonCompleteContents.GoToNext || _completeCount <= 0)
				{
					if (!_uesLottery && SingletonBase<PlayerDungeon>.Instance.RewardHolder.ResultPrizeType != 0)
					{
						PlayLottery();
						nowState = WorkState.LOTTERY;
					}
					else if (SingletonBase<PlayerFriend>.Instance.CheckFriendship())
					{
						InviteFriend();
						nowState = WorkState.FRIENDS;
					}
					else
					{
						nowState = WorkState.FINISH;
					}
				}
				break;
			case WorkState.CONTENT:
				if (CheckEnd_Content())
				{
					_completeCount--;
					nowState = WorkState.ACCOUNT;
				}
				break;
			case WorkState.LOTTERY:
				if (CheckEnd_Lottery())
				{
					_completeCount--;
					_uesLottery = true;
					nowState = WorkState.ACCOUNT;
				}
				break;
			case WorkState.FRIENDS:
				if (CheckEnd_Firends())
				{
					_completeCount--;
					PlayerFriend.currentHelper = null;
					nowState = WorkState.ACCOUNT;
				}
				break;
			case WorkState.FINISH:
				SingletonBase<PlayerDungeon>.Instance.ExitGame();
				nowState = WorkState.NONE;
				break;
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			RewardHolder rewardHolder = SingletonBase<PlayerDungeon>.Instance.RewardHolder;
			if (rewardHolder.GameType != 0)
			{
				_dungeonCompleteLottery.gameObject.SetActive(value: false);
				_dungeonCompleteContents.gameObject.SetActive(value: false);
				_dungeonCompleteFriend.gameObject.SetActive(value: false);
				_tweenTitle.SetActive(value: false);
				_completeCount = 3;
				nowState = WorkState.CONTENT;
				PlayContents();
			}
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}
	}
}
