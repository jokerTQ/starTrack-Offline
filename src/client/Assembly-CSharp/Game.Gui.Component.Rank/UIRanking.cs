using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Challenge;
using Game.Player.General;
using Game.Player.Ranking;
using UnityEngine;

namespace Game.Gui.Component.Rank
{
	public class UIRanking : MonoBehaviour
	{
		[Serializable]
		public class RankingInfo
		{
			public int _playerRank;

			public int _playerScore;

			public int _topScore;

			public float _rankingTimer;

			public List<ChallengeRanking> _rankingList;

			public RankingInfo()
			{
				_playerRank = 0;
				_playerScore = 0;
				_topScore = 0;
				_rankingTimer = 0f;
				_rankingList = new List<ChallengeRanking>();
			}
		}

		public float coolDownTime = 60f;

		[SerializeField]
		private UIButton _btnPower;

		[SerializeField]
		private UIButton _btnBracerLv;

		[SerializeField]
		private UIButton _btnMira;

		[SerializeField]
		private UIButton _btnRoleStar;

		[SerializeField]
		private UIButton _btnRoleLv;

		[SerializeField]
		private UILabel _topHighScore;

		[SerializeField]
		private UILabel _playerScore;

		[SerializeField]
		private UILabel _playerRank;

		[SerializeField]
		private UICustomGrid _grid;

		[SerializeField]
		private UICustomScrollView _scrollView;

		public RankingInfo[] _rankingInfo = new RankingInfo[5];

		[SerializeField]
		private UICustomScrollViewItem[] _itemList;

		[SerializeField]
		private GameObject _blockCollider;

		private int _nextMode;

		private int _nowMode;

		private void Awake()
		{
			_grid.onDragChangeItem = OnGridDragChange;
			_itemList = _grid.GetComponentsInChildren<UICustomScrollViewItem>(includeInactive: true);
			UIEventListener.Get(_btnPower.gameObject).onClick = OnClickRankPower;
			UIEventListener.Get(_btnBracerLv.gameObject).onClick = OnClickRankBracerLv;
			UIEventListener.Get(_btnMira.gameObject).onClick = onClickRankMira;
			UIEventListener.Get(_btnRoleStar.gameObject).onClick = onClickRankRoleStar;
			UIEventListener.Get(_btnRoleLv.gameObject).onClick = onClickRankRoleLv;
			SingletonBase<PlayerRanking>.Instance.Event.AddNotExistListener(1, RefreshRanking);
		}

		private void OnEnable()
		{
			SingletonBase<PlayerRanking>.Instance.Event.AddNotExistListener(1, RefreshRanking);
		}

		private void OnDisable()
		{
			SingletonBase<PlayerRanking>.Instance.Event.RemoveExistListener(1, RefreshRanking);
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerRanking>.Instance.Event.RemoveExistListener(1, RefreshRanking);
			}
		}

		public void Init()
		{
			InitShowRanking();
		}

		public void SetRankList(List<ChallengeRanking> list)
		{
			_rankingInfo[_nowMode]._rankingList = list;
			for (int i = 0; i < _itemList.Length; i++)
			{
				_itemList[i].gameObject.SetGoActive(bActive: false);
				ItemDataBind(i, _itemList[i]);
			}
			_scrollView.RealItemNum = _rankingInfo[_nowMode]._rankingList.Count;
			_scrollView.ResetPosition();
			_grid.Reposition();
		}

		private bool ItemDataBind(int itemIdx, UICustomScrollViewItem rankItem)
		{
			if (rankItem == null || _rankingInfo[_nowMode]._rankingList == null)
			{
				return false;
			}
			bool flag = itemIdx >= 0 && itemIdx < _rankingInfo[_nowMode]._rankingList.Count;
			if (flag)
			{
				rankItem.GetComponent<UIRankItem>().SetInfo(_rankingInfo[_nowMode]._rankingList[itemIdx].rank, _rankingInfo[_nowMode]._rankingList[itemIdx].hs.ToString(), _rankingInfo[_nowMode]._rankingList[itemIdx].playername, _rankingInfo[_nowMode]._rankingList[itemIdx].pid);
			}
			rankItem.gameObject.SetGoActive(flag);
			return flag;
		}

		private bool OnGridDragChange(int itemIdx, UICustomScrollViewItem rankItem)
		{
			if (itemIdx < 0 || itemIdx >= _rankingInfo[_nowMode]._rankingList.Count)
			{
				return false;
			}
			ItemDataBind(itemIdx, rankItem);
			return true;
		}

		public void OpenBlock()
		{
			_blockCollider.SetGoActive(bActive: true);
		}

		public void CloseBlock()
		{
			_blockCollider.SetGoActive(bActive: false);
		}

		public void InitShowRanking()
		{
			UIToggle component = _btnPower.gameObject.GetComponent<UIToggle>();
			if (!(component == null))
			{
				component.Set(state: true);
				_nowMode = 0;
				RankingRequest(0);
			}
		}

		private void RefreshRanking(RankingEvent evt)
		{
			_nowMode = _nextMode;
			RefreshSyncData(_rankingInfo[_nowMode]._rankingList);
			SetRankList(_rankingInfo[_nowMode]._rankingList);
			RefreshInfo();
			BR.GPanelMgr.UnRegPureNeedShow("RefreshRanking");
			Invoke("CloseBlock", 0.5f);
		}

		private void RefreshInfo()
		{
			_topHighScore.text = _rankingInfo[_nowMode]._topScore.ToString();
			_playerRank.text = _rankingInfo[_nowMode]._playerRank.ToString();
			_playerScore.text = _rankingInfo[_nowMode]._playerScore.ToString();
		}

		public void RefreshSyncData(List<ChallengeRanking> rankList)
		{
			if (rankList == null)
			{
				rankList = new List<ChallengeRanking>();
			}
			rankList.Clear();
			if (_rankingInfo[_nowMode] == null)
			{
				_rankingInfo[_nowMode] = new RankingInfo();
			}
			for (int i = 1; i < SingletonBase<PlayerRanking>.Instance.rankingCache.Count; i++)
			{
				ChallengeRanking challengeRanking = new ChallengeRanking();
				challengeRanking.playername = SingletonBase<PlayerRanking>.Instance.rankingCache[i].playername;
				challengeRanking.ptype = SingletonBase<PlayerRanking>.Instance.rankingCache[i].ptype;
				challengeRanking.pid = SingletonBase<PlayerRanking>.Instance.rankingCache[i].pid;
				challengeRanking.uid = SingletonBase<PlayerRanking>.Instance.rankingCache[i].uid;
				challengeRanking.rank = SingletonBase<PlayerRanking>.Instance.rankingCache[i].rank;
				challengeRanking.hs = SingletonBase<PlayerRanking>.Instance.rankingCache[i].score;
				rankList.Add(challengeRanking);
				if (challengeRanking.uid == SingletonBase<PlayerGeneral>.Instance.Uid)
				{
					_rankingInfo[_nowMode]._playerRank = SingletonBase<PlayerRanking>.Instance.rankingCache[i].rank;
					_rankingInfo[_nowMode]._playerScore = SingletonBase<PlayerRanking>.Instance.rankingCache[i].score;
				}
			}
			_rankingInfo[_nowMode]._topScore = SingletonBase<PlayerRanking>.Instance.rankingCache[0].score;
		}

		private void OnClickRankPower(GameObject go)
		{
			RankingRequest(0);
		}

		private void OnClickRankBracerLv(GameObject go)
		{
			RankingRequest(1);
		}

		private void onClickRankMira(GameObject go)
		{
			RankingRequest(2);
		}

		private void onClickRankRoleStar(GameObject go)
		{
			RankingRequest(4);
		}

		private void onClickRankRoleLv(GameObject go)
		{
			RankingRequest(3);
		}

		private void RankingRequest(int clickType)
		{
			_nextMode = clickType;
			if (_rankingInfo[clickType]._rankingTimer <= Time.realtimeSinceStartup)
			{
				_rankingInfo[clickType]._rankingTimer = Time.realtimeSinceStartup + coolDownTime;
				OpenBlock();
				BR.GPanelMgr.RegPureNeedShow("RefreshRanking");
				SingletonBase<PlayerRanking>.Instance.RequestServerRankingSync(clickType + 1);
			}
			else if (_rankingInfo[_nowMode]._rankingList.Count > 0)
			{
				_nowMode = _nextMode;
				SetRankList(_rankingInfo[_nowMode]._rankingList);
				RefreshInfo();
			}
			else
			{
				Debug.LogError(_rankingInfo[_nowMode]._rankingList.Count);
			}
		}
	}
}
