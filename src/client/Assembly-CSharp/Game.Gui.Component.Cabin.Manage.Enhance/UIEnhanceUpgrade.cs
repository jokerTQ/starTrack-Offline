using System;
using Game.AirshipSimulation;
using Game.Common;
using Game.Common.Button;
using Game.Design;
using Game.Gui.Component.Cabin.Components;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Enhance
{
	public class UIEnhanceUpgrade : UICabinSubUIBase
	{
		public delegate void OnUpgradeToTopRank();

		public delegate void OnClickConfirmBtnCB(CabinDataInfo cabinDataInfo);

		public delegate void OnUpgradeSuccessCB(R_DesignCabinRow lastCabinRow, R_DesignCabinRow curCabinRow, CabinDataInfo cabinDataInfo);

		private OnUpgradeToTopRank onUpgradeToTopRankCB;

		private OnClickConfirmBtnCB onClickConfirmBtnCB;

		private OnUpgradeSuccessCB onUpgradeSuccessCB;

		[SerializeField]
		private UISprite[] curRank;

		[SerializeField]
		private UISprite[] afterRank;

		[SerializeField]
		private ConfirmBtn confirmBtn;

		[SerializeField]
		private UIButton cancelBtn;

		[SerializeField]
		private UIHidableLabel[] bonusLabels;

		[SerializeField]
		private UIRequirmentLabel[] requirementLabels;

		private R_DesignCabinRow curCabinRow;

		public void Init()
		{
			InitBase();
			confirmBtn.Init();
			confirmBtn.AddOnClickBtnCB(CbOnClickConfirmBtn);
			for (int i = 0; i < bonusLabels.Length; i++)
			{
				bonusLabels[i].Init();
			}
			for (int j = 0; j < requirementLabels.Length; j++)
			{
				requirementLabels[j].Init();
			}
		}

		public override void Show()
		{
			base.Show();
			SetUpgradeCabinContent();
		}

		public void TriggerUpgradeDone()
		{
			if (onUpgradeSuccessCB != null)
			{
				onUpgradeSuccessCB(curCabinRow, cabinDataInfo.Row, cabinDataInfo);
			}
		}

		public void AddUpgradeSuccessCB(OnUpgradeSuccessCB callback)
		{
			onUpgradeSuccessCB = (OnUpgradeSuccessCB)Delegate.Remove(onUpgradeSuccessCB, callback);
			onUpgradeSuccessCB = (OnUpgradeSuccessCB)Delegate.Combine(onUpgradeSuccessCB, callback);
		}

		public void RemoveUpgradeSuccessCB(OnUpgradeSuccessCB callback)
		{
			onUpgradeSuccessCB = (OnUpgradeSuccessCB)Delegate.Remove(onUpgradeSuccessCB, callback);
		}

		public void AddOnClickConfirmBtnCB(OnClickConfirmBtnCB callback)
		{
			onClickConfirmBtnCB = (OnClickConfirmBtnCB)Delegate.Combine(onClickConfirmBtnCB, callback);
		}

		public void AddOnClickCancelBtnCB(EventDelegate.Callback callback)
		{
			EventDelegate.Add(cancelBtn.onClick, callback);
		}

		public void AddOnUpgradeToTopRankCB(OnUpgradeToTopRank callback)
		{
			onUpgradeToTopRankCB = (OnUpgradeToTopRank)Delegate.Combine(onUpgradeToTopRankCB, callback);
		}

		public override void Refresh()
		{
			if (base.IsShowing)
			{
				SetUpgradeCabinContent();
			}
		}

		private void SetUpgradeCabinContent()
		{
			curCabinRow = cabinDataInfo.Row;
			if (curCabinRow.UpgradeCabinID == 0 && onUpgradeToTopRankCB != null)
			{
				onUpgradeToTopRankCB();
			}
			else
			{
				if (!RTDesignUtil.CabinForm.HasRow(curCabinRow.UpgradeCabinID))
				{
					return;
				}
				R_DesignCabinRow row = RTDesignUtil.CabinForm.GetRow(curCabinRow.UpgradeCabinID);
				UICabinUtil.SetCabinRank(RTDesignUtil.CabinForm, curCabinRow, curRank);
				UICabinUtil.SetCabinRank(RTDesignUtil.CabinForm, row, afterRank);
				int num = 0;
				string text = string.Empty;
				for (int i = 0; i < row.AdditionValueMap.Count; i++)
				{
					for (int j = 0; j < curCabinRow.AdditionValueMap.Count; j++)
					{
						text = GetBonusTextByAdditionType(curCabinRow.AdditionValueMap[j], row.AdditionValueMap[i]);
						if (!string.IsNullOrEmpty(text))
						{
							break;
						}
					}
					if (text == null)
					{
						text = GetBonusTextByAdditionType(null, row.AdditionValueMap[i]);
					}
					if (!string.IsNullOrEmpty(text))
					{
						SetBonusLabel(num, text);
						num++;
					}
				}
				for (int k = 0; k < bonusLabels.Length; k++)
				{
					if (k >= num)
					{
						bonusLabels[k].Hide();
					}
				}
				if (!RTDesignUtil.CostForm.HasRow(curCabinRow.UpgradePrice))
				{
					Log.Warn("designCostForm.HasRow = false. ID : " + curCabinRow.UpgradePrice);
					confirmBtn.IsEnable = false;
				}
				else
				{
					R_DesignCostRow row2 = RTDesignUtil.CostForm.GetRow(curCabinRow.UpgradePrice);
					confirmBtn.IsEnable = UICabinUtil.ProcessCostLabels(requirementLabels, row2);
				}
			}
		}

		private string GetBonusTextByAdditionType(CabinAdditionDataValue curAdditionData, CabinAdditionDataValue nextAdditionData)
		{
			if (nextAdditionData.AdditionType <= 0)
			{
				return string.Empty;
			}
			string result = string.Empty;
			if (curAdditionData != null)
			{
				if (curAdditionData.AdditionType == nextAdditionData.AdditionType)
				{
					if (nextAdditionData.AdditionType != 8)
					{
						result = ((nextAdditionData.AdditionType != 14 && nextAdditionData.AdditionType != 15) ? ((nextAdditionData.AdditionType != 12) ? UICabinUtil.GetBonusValueText(nextAdditionData.DescText, curAdditionData.Values[0], nextAdditionData.Values[0]) : UICabinUtil.GetBonusValueText(nextAdditionData.DescText, curAdditionData.Values[0] - curAdditionData.Values[1], nextAdditionData.Values[0] - nextAdditionData.Values[1])) : UICabinUtil.GetBonusValueText(nextAdditionData.DescText, curAdditionData.Values[1], nextAdditionData.Values[1]));
					}
					else
					{
						string exploreSkillName = UICabinUtil.GetExploreSkillName(nextAdditionData.Values[0]);
						result = UICabinUtil.GetBonusExplorationSkillText(exploreSkillName, nextAdditionData.DescText, curAdditionData.Values[1], nextAdditionData.Values[1]);
					}
				}
			}
			else if (nextAdditionData.AdditionType == 8)
			{
				string exploreSkillName2 = UICabinUtil.GetExploreSkillName(nextAdditionData.Values[0]);
				result = string.Format("[00FF00]" + nextAdditionData.DescText + "[-]", exploreSkillName2, nextAdditionData.Values[1]);
			}
			else if (nextAdditionData.AdditionType == 12)
			{
				result = UICabinUtil.GetBonusValueText(nextAdditionData.DescText, 0, nextAdditionData.Values[0] - nextAdditionData.Values[1]);
			}
			else if (nextAdditionData.Values[0] > 0)
			{
				result = string.Format("[00FF00]" + nextAdditionData.DescText + "[-]", $" +{nextAdditionData.Values[0]}", string.Empty);
			}
			return result;
		}

		private void SetBonusLabel(int index, string discripStr)
		{
			if (index >= bonusLabels.Length)
			{
				Log.Warn("index > bonusLabels.Length. index " + index);
			}
			else
			{
				bonusLabels[index].SetText(discripStr);
			}
		}

		private void CbOnClickConfirmBtn()
		{
			BR.GSceneMgr.ShowConfirmCacelMsg(800054, CbDoOnClickConfirmBtnCB, null);
		}

		private void CbDoOnClickConfirmBtnCB(UnitSettingOption[] unitSettingOption)
		{
			if (onClickConfirmBtnCB != null)
			{
				onClickConfirmBtnCB(cabinDataInfo);
			}
		}
	}
}
