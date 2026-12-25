using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common;
using Game.Common.Button;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Design;
using Game.Gui.Component.Cabin;
using Game.Gui.Component.Common;
using Game.Gui.Panel;
using Game.Gui.Panel.Production;
using Game.Player.Currency;
using Game.Player.Energy;
using Game.Player.Role;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Production.Summery.Components
{
	public class SummeryProductPageItem : UIPageItemBase
	{
		public delegate void OnClickBtnCB(CabinDataInfo cabinDataInfo, R_DesignCabinRecipeRow recipeRow, int productLineIndexFromZero);

		private OnClickBtnCB onClickCollectBtnCB;

		private OnClickBtnCB onClickHasteAPBtnCB;

		private OnClickBtnCB onClickCancleBtnCB;

		[SerializeField]
		private UISprite chaSprite;

		[SerializeField]
		private UILabel cabinNameLabel;

		[SerializeField]
		private UILabel cabinRankLabel;

		[SerializeField]
		private Transform itemDataParent;

		[SerializeField]
		private UISprite itemIconSprite;

		[SerializeField]
		private UILabel itemNameLabel;

		[SerializeField]
		private UILabel itemCountLabel;

		[SerializeField]
		private GameObject processParentObj;

		[SerializeField]
		private UILabel apRequireLabel;

		[SerializeField]
		private GameObject hasteMsgObj;

		[SerializeField]
		private UILabel processTimeLabel;

		[SerializeField]
		private ConfirmBtn speedUpBtn;

		[SerializeField]
		private ConfirmBtn stopBtn;

		[SerializeField]
		private ConfirmBtn collectBtn;

		[SerializeField]
		private ConfirmBtn createBtn;

		[SerializeField]
		private UILabel _spendTitalLabel;

		private float processTime;

		private float lastProcessTime;

		private R_DesignCabinRecipeRow recipeRow;

		private ProductLineData curProductLineData;

		private bool _isAp = true;

		public void Init()
		{
			speedUpBtn.Init();
			speedUpBtn.AddOnClickBtnCB(CbOnClickHasteAPBtn);
			stopBtn.Init();
			stopBtn.AddOnClickBtnCB(CbOnClickCancleBtn);
			collectBtn.Init();
			collectBtn.AddOnClickBtnCB(CbOnClickCollectBtn);
			createBtn.Init();
			createBtn.AddOnClickBtnCB(CbOnClickCreateBtn);
		}

		public void SetValue(ProductLineData productLineData)
		{
			curProductLineData = productLineData;
			SetCabinInfo(productLineData.cabinDataInfo);
			SetChaInfo(productLineData.cabinDataInfo);
			SetItemProcessMode(productLineData.GetProductLinePara());
			Show();
		}

		public void UpdateProcessTime()
		{
			if (isHiding || processTime <= 0f)
			{
				return;
			}
			processTime -= RealTime.deltaTime;
			if (processTime < 0f)
			{
				processTime = 0f;
			}
			if (lastProcessTime - processTime > 1f || (processTime == 0f && lastProcessTime != 0f))
			{
				lastProcessTime = processTime;
				processTimeLabel.text = UICabinUtil.GetTimeStringFromSeconds((int)processTime);
				if (processTime == 0f)
				{
					SetProcessingMode(curProductLineData.GetProductLinePara());
				}
			}
		}

		public void AddOnClickCollectBtnCB(OnClickBtnCB callback)
		{
			onClickCollectBtnCB = (OnClickBtnCB)Delegate.Combine(onClickCollectBtnCB, callback);
		}

		public void AddOnClickHasteAPBtnCB(OnClickBtnCB callback)
		{
			onClickHasteAPBtnCB = (OnClickBtnCB)Delegate.Combine(onClickHasteAPBtnCB, callback);
		}

		public void AddOnClickCancleBtnCB(OnClickBtnCB callback)
		{
			onClickCancleBtnCB = (OnClickBtnCB)Delegate.Combine(onClickCancleBtnCB, callback);
		}

		private void CbOnClickCollectBtn()
		{
			if (onClickCollectBtnCB != null)
			{
				onClickCollectBtnCB(curProductLineData.cabinDataInfo, recipeRow, curProductLineData.productIndex - 1);
			}
		}

		private void OnConfirmHasteAPDo(UnitSettingOption[] obj)
		{
			if (onClickHasteAPBtnCB != null)
			{
				onClickHasteAPBtnCB(curProductLineData.cabinDataInfo, recipeRow, curProductLineData.productIndex - 1);
			}
		}

		private void CbOnClickHasteAPBtn()
		{
			int contentID = ((!_isAp) ? TextID.PRODUCTION_HASTE_BC : TextID.PRODUCTION_HASTE_AP);
			SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(contentID, OnConfirmHasteAPDo, null, UnitSettingOption.TextFormatParam(apRequireLabel.text));
		}

		private void OnConfirmCancelDo(UnitSettingOption[] obj)
		{
			if (onClickCancleBtnCB != null)
			{
				onClickCancleBtnCB(curProductLineData.cabinDataInfo, recipeRow, curProductLineData.productIndex - 1);
			}
		}

		private void CbOnClickCancleBtn()
		{
			SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(TextID.PRODUCTION_CANCEL, OnConfirmCancelDo, null);
		}

		private void OnPnlProductionLaunchedDo()
		{
			PanelProduction panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelProduction>("panel_production");
			if (curProductLineData != null)
			{
				CabinDataInfo cabinDataInfo = curProductLineData.cabinDataInfo;
				List<R_DesignCabinRecipeRow> totalRecipeOfCabin = UICabinUtil.GetTotalRecipeOfCabin(cabinDataInfo, null);
				panel.SetContent(totalRecipeOfCabin);
				panel.SetCabinInfo(cabinDataInfo, curProductLineData.productIndex);
			}
			else
			{
				Log.Warn("curProductLineData = null");
			}
			panel.Show();
			PanelProductionSummery panel2 = SingletonBase<PanelManager>.Instance.GetPanel<PanelProductionSummery>("panel_production_summery");
			panel.AddBackToCB(panel2.Refresh);
			panel.AddServerResponseCB(panel2.Refresh);
		}

		private void cb_PnlProductionGot(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelUtil.CheckToLaunchPanel("panel_production", PanelAnchor.Center, OnPnlProductionLaunchedDo, PanelControlOption.ActivePanel, -1);
		}

		private void CbOnClickCreateBtn()
		{
			SingletonBase<PanelManager>.Instance.LaunchPanel("panel_production", PanelAnchor.Center, cb_PnlProductionGot, PanelControlOption.ActivePanel);
		}

		private void SetCabinInfo(CabinDataInfo cabinDataInfo)
		{
			R_DesignCabinRow row = cabinDataInfo.Row;
			cabinNameLabel.text = row.CabinNameString;
			cabinRankLabel.text = $"LV{row.CabinRank}";
			bool isEnable = cabinDataInfo.IsCabinLife();
			createBtn.IsEnable = isEnable;
		}

		private void SetChaInfo(CabinDataInfo cabinDataInfo)
		{
			string[] crewUIDs = cabinDataInfo.GetCrewUIDs();
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(crewUIDs[0]);
			AtlasUtil.LoadAtlas(role.Portrait110, chaSprite);
		}

		private void SetItemProcessMode(List<int> productLineParams)
		{
			if (productLineParams == null || productLineParams.Count == 0)
			{
				SetIdleMode();
			}
			else if (productLineParams.Count >= 4)
			{
				SetProcessingMode(productLineParams);
			}
		}

		private void SetIdleMode()
		{
			itemIconSprite.enabled = false;
			itemNameLabel.enabled = false;
			itemCountLabel.enabled = false;
			processParentObj.SetGoActive(bActive: false);
			collectBtn.Hide();
			createBtn.Show();
		}

		private void SetProcessingMode(List<int> productLineParams)
		{
			createBtn.Hide();
			itemIconSprite.enabled = true;
			itemNameLabel.enabled = true;
			itemCountLabel.enabled = true;
			if (productLineParams == null || productLineParams.Count < 4)
			{
				Log.Warn("productLineParams == null || productLineParams.Count < 4");
				return;
			}
			int recipeID = productLineParams[0];
			int totalTime = productLineParams[1];
			int num = productLineParams[2];
			int num2 = productLineParams[3];
			recipeRow = UICabinUtil.SetRecipeItemTitle(recipeID, itemNameLabel, itemIconSprite);
			bool flag = UICabinUtil.IsHasteEnable(recipeRow);
			processParentObj.SetGoActive(bActive: true);
			if (num <= 0)
			{
				speedUpBtn.Hide();
				collectBtn.Show();
				hasteMsgObj.SetGoActive(bActive: false);
			}
			else
			{
				if (flag)
				{
					speedUpBtn.Show();
				}
				else
				{
					speedUpBtn.Hide();
				}
				collectBtn.Hide();
				hasteMsgObj.SetGoActive(flag);
			}
			int recipeItem = UICabinUtil.GetRecipeItem(num2, recipeRow, ref _isAp);
			recipeItem = UICabinUtil.GetNowTimeRequireNum(recipeItem, num, totalTime);
			apRequireLabel.text = recipeItem.ToString();
			bool flag2;
			if (_isAp)
			{
				_spendTitalLabel.text = CommonUtil.GetText(800108);
				flag2 = SingletonBase<PlayerEnergy>.Instance.GetEnergy(EnergyType.Action) < recipeItem;
			}
			else
			{
				_spendTitalLabel.text = CommonUtil.GetText(800109);
				flag2 = SingletonBase<PlayerCurrency>.Instance.CanWithdraw(CurrencyType.Cash, recipeItem);
			}
			if (flag2)
			{
				apRequireLabel.color = Color.white;
			}
			else
			{
				apRequireLabel.color = Color.gray;
			}
			speedUpBtn.IsEnable = flag2;
			itemCountLabel.text = $"X{num2}";
			processTimeLabel.text = UICabinUtil.GetTimeStringFromSeconds(num);
			lastProcessTime = (processTime = num);
		}
	}
}
