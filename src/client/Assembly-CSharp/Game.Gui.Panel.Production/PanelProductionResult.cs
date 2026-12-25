#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Cabin;
using Game.Gui.Component.Production;
using Game.Player.Airship;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel.Production
{
	public class PanelProductionResult : PanelBase
	{
		private struct ReadyCollectProduct
		{
			public int slotID;

			public int productLineIndex;

			public int recipeRowID;
		}

		private const string PANEL_LOADING_LOCK_KEY = "PanelProductionResult";

		private Action confirmCB;

		[SerializeField]
		private UIProductionResult uiProductionResult;

		private int productNeedAutoCollectNum;

		private bool isEnableCheckNextProductCollection;

		private bool isWaitingServerResponse;

		private bool isServerSayOK;

		private int recipeRowID;

		private AirshipEvent airshipEventPara;

		protected override void OnPanelAwake()
		{
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(52, CbHarvestSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(53, CbHarvestFail);
			uiProductionResult.Init();
		}

		protected override void OnPanelStart()
		{
			uiProductionResult.AddOnClickConfirmBtnCB(CbOnClickConfirmBtn);
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(52, CbHarvestSuccess);
			SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(53, CbHarvestFail);
		}

		public void Show()
		{
			uiProductionResult.Show();
		}

		public void Hide()
		{
			uiProductionResult.Hide();
		}

		public void SetContent(Dictionary<int, int> resultItemDataDic, List<bool> isBigSuccessList, int productType)
		{
			uiProductionResult.SetContent(resultItemDataDic, isBigSuccessList, productType);
		}

		public void AddOnClickConfirmBtn(Action callback)
		{
			confirmCB = (Action)Delegate.Combine(confirmCB, callback);
		}

		public void CheckRoleHarvestInCabin(string[] roleUIDs)
		{
			if (roleUIDs == null || roleUIDs.Length == 0)
			{
				TriggerConfirmCB();
			}
			Timing.RunCoroutine(ProcessRoleHarvestInCabin(roleUIDs));
		}

		private void StartCollectProduct(int cabinSlotID, int recipeRowID, int productLineIndex)
		{
			OpenPanelLoadingMinor();
			SingletonBase<PlayerAirship>.Instance.HarvestProduct(cabinSlotID, productLineIndex, 0f);
			this.recipeRowID = recipeRowID;
			isEnableCheckNextProductCollection = false;
			isWaitingServerResponse = true;
			Timing.RunCoroutine(WaitForServerResponse());
		}

		private void CbOnClickConfirmBtn()
		{
			if (productNeedAutoCollectNum > 0)
			{
				isEnableCheckNextProductCollection = true;
			}
			else
			{
				TriggerConfirmCB();
			}
		}

		private void TriggerConfirmCB()
		{
			if (confirmCB != null)
			{
				confirmCB();
				confirmCB = null;
			}
		}

		private IEnumerator<float> ProcessRoleHarvestInCabin(string[] roleUIDs)
		{
			List<ReadyCollectProduct> readyCollectProducts = new List<ReadyCollectProduct>();
			for (int a = 0; a < roleUIDs.Length; a++)
			{
				int cabinSlotID = SingletonBase<PlayerAirship>.Instance.GetCrewLocation(roleUIDs[a]);
				if (cabinSlotID == 0)
				{
					continue;
				}
				if (!SingletonBase<PlayerAirship>.Instance.CabinList.ContainsKey(cabinSlotID))
				{
					Log.Warn("PlayerAirship.Instance.CabinList.ContainsKey(cabinSlotID)");
					yield break;
				}
				List<int> productLinePara = null;
				CabinDataInfo cabinDataInfo = SingletonBase<PlayerAirship>.Instance.CabinList[cabinSlotID];
				for (int j = 1; j <= cabinDataInfo.ProduceLineCount; j++)
				{
					if (cabinDataInfo.ProduceLine.ContainsKey(j))
					{
						productLinePara = cabinDataInfo.ProduceLine[j];
						if (productLinePara != null && productLinePara.Count != 0 && productLinePara.Count == 4 && productLinePara[2] == 0)
						{
							readyCollectProducts.Add(new ReadyCollectProduct
							{
								slotID = cabinSlotID,
								productLineIndex = j,
								recipeRowID = productLinePara[0]
							});
						}
					}
				}
			}
			productNeedAutoCollectNum = readyCollectProducts.Count;
			if (productNeedAutoCollectNum == 0)
			{
				TriggerConfirmCB();
				yield break;
			}
			for (int i = 0; i < readyCollectProducts.Count; i++)
			{
				productNeedAutoCollectNum--;
				isEnableCheckNextProductCollection = false;
				StartCollectProduct(readyCollectProducts[i].slotID, readyCollectProducts[i].recipeRowID, readyCollectProducts[i].productLineIndex);
				while (isWaitingServerResponse || !isEnableCheckNextProductCollection)
				{
					yield return Timing.WaitForOneFrame;
				}
			}
		}

		private void CbHarvestSuccess(AirshipEvent e)
		{
			Log.Debug("CbHarvestSuccess");
			airshipEventPara = e;
			isServerSayOK = true;
			isWaitingServerResponse = false;
		}

		private void CbHarvestFail(AirshipEvent e)
		{
			Log.Debug("CbHarvestFail");
			airshipEventPara = e;
			isServerSayOK = false;
			isWaitingServerResponse = false;
		}

		private void OpenPanelLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("PanelProductionResult");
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
					Log.Warn("Wait too long in PanelProductionResult.");
					BR.GPanelMgr.UnRegPureNeedShow("PanelProductionResult");
					BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			if (isServerSayOK)
			{
				SetContent(airshipEventPara.ProductionList, UICabinUtil.CheckProductionIsBigSuccess(recipeRowID, airshipEventPara.ProductionList), airshipEventPara.ProductType);
				Show();
			}
			airshipEventPara = null;
			BR.GPanelMgr.UnRegPureNeedShow("PanelProductionResult");
		}
	}
}
