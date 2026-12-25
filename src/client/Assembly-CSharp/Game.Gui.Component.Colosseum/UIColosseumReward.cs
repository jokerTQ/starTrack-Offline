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
	public class UIColosseumReward : MonoBehaviour
	{
		private const string LOADING_LOCK_KEY = "UIColosseumReward";

		[SerializeField]
		private UIRewardSetting uiRewardSetting;

		[SerializeField]
		private UIRewardPageContent pageContent;

		private bool isWaitingServerResponse;

		private bool isServerSayOK;

		private List<List<ArenaRewardBlock>> allRewardList;

		private int curRewardListIndex;

		private void Distory()
		{
			SingletonBase<PlayerArena>.Instance.Event.RemoveExistListener(5, CbRequestRewardSuccess);
		}

		private void Awake()
		{
			uiRewardSetting.Init();
			uiRewardSetting.AddOnClickRewardTypeBtnCb(ChangeRewardListIndex);
			pageContent.Init();
			SingletonBase<PlayerArena>.Instance.Event.AddNotExistListener(5, CbRequestRewardSuccess);
		}

		public void ChangeRewardListIndex(int index)
		{
			if (curRewardListIndex != index)
			{
				curRewardListIndex = index;
				SetRewardList();
			}
		}

		public void RequestReward()
		{
			curRewardListIndex = 0;
			if (!SingletonBase<PlayerArena>.Instance.DoRewardList())
			{
				SetRewardList();
				return;
			}
			BR.GPanelMgr.RegPureNeedShow("UIColosseumReward");
			isWaitingServerResponse = true;
			isServerSayOK = false;
			Timing.RunCoroutine(WaitForServerResponse());
		}

		private void SetRewardList()
		{
			allRewardList = SingletonBase<PlayerArena>.Instance.RewardBlockList;
			if (allRewardList.Count == 0)
			{
				pageContent.SetContent(null);
				return;
			}
			curRewardListIndex = Mathf.Clamp(curRewardListIndex, 0, allRewardList.Count);
			pageContent.index = curRewardListIndex;
			pageContent.SetContent(allRewardList[curRewardListIndex]);
		}

		private void CbRequestRewardSuccess(ArenaEvent e)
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
					BR.GPanelMgr.UnRegPureNeedShow("UIColosseumReward");
					BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			BR.GPanelMgr.UnRegPureNeedShow("UIColosseumReward");
			if (isServerSayOK)
			{
				SetRewardList();
			}
		}
	}
}
