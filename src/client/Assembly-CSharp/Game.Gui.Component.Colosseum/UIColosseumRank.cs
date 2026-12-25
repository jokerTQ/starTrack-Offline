#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Player.Arena;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIColosseumRank : MonoBehaviour
	{
		private const string LOADING_LOCK_KEY = "UIColosseumRank";

		private const int _RANK_RANGE = 25;

		[SerializeField]
		private UIRankSetting uiRankSetting;

		[SerializeField]
		private UIRankPageContent uiRankPageContent;

		private bool isWaitingServerResponse;

		private bool isServerSayOK;

		private void Distory()
		{
			SingletonBase<PlayerArena>.Instance.Event.RemoveExistListener(3, CbRequestRankSuccess);
		}

		private void Awake()
		{
			uiRankSetting.Init();
			uiRankPageContent.Init();
			SingletonBase<PlayerArena>.Instance.Event.AddNotExistListener(3, CbRequestRankSuccess);
			uiRankSetting.AddOnClickRankRequestBtnCB(0, CbRequestRank0To50);
			uiRankSetting.AddOnClickRankRequestBtnCB(1, CbRequestMyRank);
		}

		public void CbRequestMyRank()
		{
			if (SingletonBase<PlayerArena>.Instance.IndividualGeneral != null && SingletonBase<PlayerArena>.Instance.MyArenaTeam != null)
			{
				BR.GPanelMgr.RegPureNeedShow("UIColosseumRank");
				isWaitingServerResponse = true;
				isServerSayOK = false;
				uiRankPageContent.FocusRank = SingletonBase<PlayerArena>.Instance.IndividualGeneral.rank;
				int num = SingletonBase<PlayerArena>.Instance.IndividualGeneral.rank - 25;
				if (num < 0)
				{
					num = 0;
				}
				int minRank = SingletonBase<PlayerArena>.Instance.IndividualGeneral.rank + 25;
				SingletonBase<PlayerArena>.Instance.RequestServerArenaRanking(num, minRank);
				Timing.RunCoroutine(WaitForServerResponse());
			}
		}

		private void CbRequestRank0To50()
		{
			BR.GPanelMgr.RegPureNeedShow("UIColosseumRank");
			isWaitingServerResponse = true;
			isServerSayOK = false;
			uiRankPageContent.FocusRank = 0;
			SingletonBase<PlayerArena>.Instance.RequestServerArenaRanking(0, 50);
			Timing.RunCoroutine(WaitForServerResponse());
		}

		private void CbRequestRank51To100()
		{
			BR.GPanelMgr.RegPureNeedShow("UIColosseumRank");
			isWaitingServerResponse = true;
			isServerSayOK = false;
			uiRankPageContent.FocusRank = 51;
			SingletonBase<PlayerArena>.Instance.RequestServerArenaRanking(51, 100);
			Timing.RunCoroutine(WaitForServerResponse());
		}

		private void CbRequestRankSuccess(ArenaEvent e)
		{
			Log.Debug("CbRequestRankSuccess");
			isWaitingServerResponse = false;
			isServerSayOK = true;
		}

		private IEnumerator<float> WaitForServerResponse()
		{
			yield return Timing.WaitForSeconds(0.7f);
			float waitingTimer = 0f;
			while (isWaitingServerResponse)
			{
				waitingTimer += Time.deltaTime;
				if (waitingTimer > 20f)
				{
					Log.Warn("Wait too long in PanelCabinManage.");
					BR.GPanelMgr.UnRegPureNeedShow("UIColosseumRank");
					BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			BR.GPanelMgr.UnRegPureNeedShow("UIColosseumRank");
			if (isServerSayOK)
			{
				uiRankPageContent.SetContent(SingletonBase<PlayerArena>.Instance.rankingCache);
			}
		}
	}
}
