using System;
using Game.AirshipSimulation;
using Game.Common;
using Game.Common.Button;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Cabin;
using Game.Gui.Component.Orbment.Common;
using Game.Player.Backpack;
using Game.Player.Currency;
using Game.Player.Energy;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Production.Detail
{
	public class UIProductionDetail : UIProductionBase
	{
		public delegate void OnClickCreateBtnCB(R_DesignCabinRecipeRow designCabinRecipeRow, int stackNum);

		private OnClickCreateBtnCB onClickCreateBtnCB;

		private OnClickCreateBtnCB onClickCreateByHasteAPBtnCB;

		[SerializeField]
		private UIRecipeRequirmentLabel[] recipeRequirmentLabels;

		[SerializeField]
		private UILabel recipeNameLabel;

		[SerializeField]
		private UILabel recipeDiscripLabel;

		[SerializeField]
		private UILabel timeLabel;

		[SerializeField]
		private UILabel hasteAPLabel;

		[SerializeField]
		private UIQuartzHint uiQuartzHint;

		[SerializeField]
		private ConfirmBtn createBtn;

		[SerializeField]
		private ConfirmBtn hasteAPBtn;

		[SerializeField]
		private UIReciprStackHandler reciprStackHandler;

		[SerializeField]
		private GameObject havingLabelSetObj;

		[SerializeField]
		private UILabel havingRecipeLabel;

		[SerializeField]
		private UILabel _spendTitalLabel;

		private int curRequirNum;

		private bool _isAp = true;

		private R_DesignCabinRecipeRow designCabinRecipeRow;

		protected override void Awake()
		{
			base.Awake();
			for (int i = 0; i < recipeRequirmentLabels.Length; i++)
			{
				recipeRequirmentLabels[i].Init();
			}
			reciprStackHandler.Init();
			reciprStackHandler.AddAddStackCB(UpdateRequireByStackNum);
			reciprStackHandler.AddDecreaseStackCB(UpdateRequireByStackNum);
			createBtn.Init();
			createBtn.AddOnClickBtnCB(CbOnClickCreateBtn);
			hasteAPBtn.Init();
			hasteAPBtn.AddOnClickBtnCB(CbOnClickHasteApBtn);
		}

		public void SetContent(R_DesignCabinRecipeRow designCabinRecipeRow)
		{
			if (!designCabinRecipeRow.IsAvailable())
			{
				Log.Warn("designCabinRecipeRow == null");
				return;
			}
			this.designCabinRecipeRow = designCabinRecipeRow;
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(designCabinRecipeRow.RecipeID[0]);
			if (!row.IsAvailable())
			{
				Log.Warn("itemRow == null " + designCabinRecipeRow.RecipeID[0]);
			}
			if (string.IsNullOrEmpty(designCabinRecipeRow.TitleStr))
			{
				int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(row.Id);
				if (itemCount > 0)
				{
					havingLabelSetObj.SetGoActive(bActive: true);
					havingRecipeLabel.text = itemCount.ToString();
				}
				else
				{
					havingLabelSetObj.SetGoActive(bActive: false);
				}
				recipeNameLabel.text = row.ItemName;
			}
			else
			{
				havingLabelSetObj.SetGoActive(bActive: false);
				recipeNameLabel.text = designCabinRecipeRow.TitleStr;
			}
			if (string.IsNullOrEmpty(designCabinRecipeRow.DescStr))
			{
				recipeDiscripLabel.text = row.Note1;
			}
			else
			{
				recipeDiscripLabel.text = designCabinRecipeRow.DescStr;
			}
			reciprStackHandler.SetValue(designCabinRecipeRow);
			UpdateRequireByStackNum();
			Show();
		}

		public void AddOnClickCreateBtnCB(OnClickCreateBtnCB callback)
		{
			onClickCreateBtnCB = (OnClickCreateBtnCB)Delegate.Combine(onClickCreateBtnCB, callback);
		}

		public void AddOnClickCreateByHasteAPBtnCB(OnClickCreateBtnCB callback)
		{
			onClickCreateByHasteAPBtnCB = (OnClickCreateBtnCB)Delegate.Combine(onClickCreateByHasteAPBtnCB, callback);
		}

		private void CbOnClickCreateBtn()
		{
			if (onClickCreateBtnCB != null)
			{
				onClickCreateBtnCB(designCabinRecipeRow, reciprStackHandler.CurStackNum);
			}
		}

		private void OnConfirmHasteAp(UnitSettingOption[] obj)
		{
			if (onClickCreateByHasteAPBtnCB != null)
			{
				onClickCreateByHasteAPBtnCB(designCabinRecipeRow, reciprStackHandler.CurStackNum);
			}
		}

		private void CbOnClickHasteApBtn()
		{
			int contentID = ((!_isAp) ? TextID.PRODUCTION_HASTE_BC : TextID.PRODUCTION_HASTE_AP);
			BR.GSceneMgr.ShowConfirmCacelMsg(contentID, OnConfirmHasteAp, null, UnitSettingOption.TextFormatParam(hasteAPLabel.text));
		}

		private void UpdateRequireByStackNum()
		{
			curRequirNum = UICabinUtil.GetRecipeItem(reciprStackHandler.CurStackNum, designCabinRecipeRow, ref _isAp);
			hasteAPLabel.text = curRequirNum.ToString();
			if (_isAp)
			{
				_spendTitalLabel.text = CommonUtil.GetText(800108);
			}
			else
			{
				_spendTitalLabel.text = CommonUtil.GetText(800109);
			}
			int totalSec = reciprStackHandler.CurStackNum * designCabinRecipeRow.RecipeTime * 60;
			timeLabel.text = GetRecipeTimeString(totalSec);
			R_DesignCostRow row = RTDesignUtil.CostForm.GetRow(designCabinRecipeRow.RecipePrice);
			if (!UICabinUtil.ProcessCostLabels(recipeRequirmentLabels, row, reciprStackHandler.CurStackNum))
			{
				createBtn.IsEnable = false;
				hasteAPBtn.IsEnable = false;
			}
			else
			{
				createBtn.IsEnable = true;
				if (_isAp)
				{
					hasteAPBtn.IsEnable = SingletonBase<PlayerEnergy>.Instance.GetEnergy(EnergyType.Action) >= curRequirNum;
				}
				else
				{
					hasteAPBtn.IsEnable = SingletonBase<PlayerCurrency>.Instance.CanWithdraw(CurrencyType.Cash, curRequirNum);
				}
			}
			hasteAPBtn.gameObject.SetGoActive(UICabinUtil.IsHasteEnable(designCabinRecipeRow));
		}

		private string GetRecipeTimeString(int totalSec)
		{
			int num = totalSec / 3600;
			int num2 = totalSec / 60 % 60;
			int num3 = totalSec % 60;
			return $"{num:00}:{num2:00}:{num3:00}";
		}
	}
}
