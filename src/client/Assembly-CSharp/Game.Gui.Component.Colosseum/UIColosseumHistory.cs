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
	public class UIColosseumHistory : MonoBehaviour
	{
		private const string LOADING_LOCK_KEY = "UIColosseumHistory";

		[SerializeField]
		private UIHistoryPageContent pageContent;

		private bool isWaitingServerResponse;

		private bool isServerSayOK;

		private void Distory()
		{
			SingletonBase<PlayerArena>.Instance.Event.RemoveExistListener(4, CbRequestRankSuccess);
		}

		private void Awake()
		{
			pageContent.Init();
			pageContent.AddOnClickFightAgainBtnCB(CbRequestFightAgain);
			SingletonBase<PlayerArena>.Instance.Event.AddNotExistListener(4, CbRequestRankSuccess);
		}

		public void RequestFightRecord()
		{
			BR.GPanelMgr.RegPureNeedShow("UIColosseumHistory");
			isWaitingServerResponse = true;
			isServerSayOK = false;
			SingletonBase<PlayerArena>.Instance.RequestServerFightRecord();
			Timing.RunCoroutine(WaitForServerResponse());
		}

		private void CbRequestFightAgain(string enemyUID)
		{
			if (SingletonBase<PlayerArena>.Instance.MyArenaTeam.teams.Count == 4)
			{
				SingletonBase<PlayerArena>.Instance.RequestServerArenaSimulationFightApply(enemyUID);
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(2651, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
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
					BR.GPanelMgr.UnRegPureNeedShow("UIColosseumHistory");
					BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			BR.GPanelMgr.UnRegPureNeedShow("UIColosseumHistory");
			if (isServerSayOK)
			{
				pageContent.SetContent(SingletonBase<PlayerArena>.Instance.fightRecordCache);
			}
		}
	}
}
