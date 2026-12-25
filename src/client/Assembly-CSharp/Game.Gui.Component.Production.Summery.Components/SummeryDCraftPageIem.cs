using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.AirshipSimulation.Bonus;
using Game.Common.Button;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Cabin;
using Game.Gui.Component.Cabin.Manage.DCraft;
using Game.Gui.Component.Common;
using Game.Player.Currency;
using Game.Player.Role;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Production.Summery.Components
{
	public class SummeryDCraftPageIem : UIPageItemBase
	{
		private UICabinDCraft.OnClickSkillBtnCB onClickActiveSkillBtnCB;

		private UICabinDCraft.OnClickSkillBtnCB onClickStopSkillBtnCB;

		[SerializeField]
		private UISprite chaSprite;

		[SerializeField]
		private UILabel cabinNameLabel;

		[SerializeField]
		private UILabel cabinRankLabel;

		[SerializeField]
		private UILabel skillNameLabel;

		[SerializeField]
		private UILabel triggerPercentLabel;

		[SerializeField]
		private GameObject activeModeParantObj;

		[SerializeField]
		private UILabel leftTimeLabel;

		[SerializeField]
		private GameObject inActiveModeParantObj;

		[SerializeField]
		private UILabel costLabel;

		[SerializeField]
		private UILabel durationTimeLabel;

		[SerializeField]
		private ConfirmBtn activeBtn;

		[SerializeField]
		private ConfirmBtn stopBtn;

		private float lastLeftSeconds;

		private float leftSeconds;

		private R_DesignCabinRecipeRow recipeRow;

		private CabinDataInfo cabinDataInfo;

		public void Init()
		{
			stopBtn.Init();
			stopBtn.AddOnClickBtnCB(CbOnClickStopBtn);
			activeBtn.Init();
			activeBtn.AddOnClickBtnCB(CbOnCliclActiveBtn);
		}

		public void SetValue(CabinDataInfo cabinDataInfo)
		{
			this.cabinDataInfo = cabinDataInfo;
			SetCabinInfo(cabinDataInfo);
			SetChaInfo(cabinDataInfo);
			SetDCraftMode(cabinDataInfo);
			Show();
		}

		public void UpdateProcessTime()
		{
			if (isHiding || leftSeconds <= 0f)
			{
				return;
			}
			leftSeconds -= RealTime.deltaTime;
			if (leftSeconds < 0f)
			{
				leftSeconds = 0f;
			}
			if (lastLeftSeconds - leftSeconds > 1f || (leftSeconds == 0f && lastLeftSeconds != 0f))
			{
				lastLeftSeconds = leftSeconds;
				leftTimeLabel.text = UICabinUtil.GetTimeStringFromSeconds((int)lastLeftSeconds);
				if (leftSeconds == 0f)
				{
					SetSkillUsingMode(usingState: false);
				}
			}
		}

		public void AddOnClickActiveBtnCB(UICabinDCraft.OnClickSkillBtnCB callback)
		{
			onClickActiveSkillBtnCB = (UICabinDCraft.OnClickSkillBtnCB)Delegate.Combine(onClickActiveSkillBtnCB, callback);
		}

		public void AddOnClickStopBtnCB(UICabinDCraft.OnClickSkillBtnCB callback)
		{
			onClickStopSkillBtnCB = (UICabinDCraft.OnClickSkillBtnCB)Delegate.Combine(onClickStopSkillBtnCB, callback);
		}

		private void CbOnCliclActiveBtn()
		{
			if (onClickActiveSkillBtnCB != null)
			{
				onClickActiveSkillBtnCB(cabinDataInfo, recipeRow, null);
			}
		}

		private void CbOnClickStopBtn()
		{
			if (onClickStopSkillBtnCB != null)
			{
				onClickStopSkillBtnCB(cabinDataInfo, recipeRow, null);
			}
		}

		private void SetCabinInfo(CabinDataInfo cabinDataInfo)
		{
			R_DesignCabinRow row = cabinDataInfo.Row;
			cabinNameLabel.text = row.CabinNameString;
			cabinRankLabel.text = $"LV{row.CabinRank}";
		}

		private void SetChaInfo(CabinDataInfo cabinDataInfo)
		{
			string[] crewUIDs = cabinDataInfo.GetCrewUIDs();
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(crewUIDs[0]);
			AtlasUtil.LoadAtlas(role.Portrait110, chaSprite);
		}

		private void SetDCraftMode(CabinDataInfo cabinDataInfo)
		{
			recipeRow = default(R_DesignCabinRecipeRow);
			int num = 0;
			CabinFinalBonusCalculator cabinFinalBonusCalculator = new CabinFinalBonusCalculator();
			cabinFinalBonusCalculator.Calculate(cabinDataInfo);
			Dictionary<BonusType, int[]> explorationSkillList = cabinFinalBonusCalculator.GetExplorationSkillList();
			if (explorationSkillList.ContainsKey(BonusType.Exploration))
			{
				num = explorationSkillList[BonusType.Exploration][0];
				if (num == 0)
				{
					Log.Warn("recipeRowID == 0");
					activeBtn.IsEnable = false;
					return;
				}
				triggerPercentLabel.text = $"{explorationSkillList[BonusType.Exploration][1]}%";
				R_DesignExploratorySkillRow exploreSkillRow = UICabinUtil.GetExploreSkillRow(num);
				skillNameLabel.text = RTDesignUtil.TextForm.GetText(exploreSkillRow.Name);
				R_DesignCostRow r_DesignCostRow = default(R_DesignCostRow);
				if (RTDesignUtil.CabinRecipeForm.HasRow(num))
				{
					recipeRow = RTDesignUtil.CabinRecipeForm.GetRow(num);
					durationTimeLabel.text = UICabinUtil.GetTimeStringFromMinutes(recipeRow.RecipeTime);
					if (RTDesignUtil.CostForm.HasRow(recipeRow.RecipePrice))
					{
						r_DesignCostRow = RTDesignUtil.CostForm.GetRow(recipeRow.RecipePrice);
						for (int i = 0; i < r_DesignCostRow.CurrType.Length; i++)
						{
							if (r_DesignCostRow.CurrType[i] == 16)
							{
								if (r_DesignCostRow.CurrAmount[i] > SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira))
								{
									costLabel.color = Color.red;
									activeBtn.IsEnable = false;
								}
								else
								{
									costLabel.color = Color.white;
									activeBtn.IsEnable = true;
								}
								costLabel.text = r_DesignCostRow.CurrAmount[i].ToString();
								break;
							}
						}
					}
					else
					{
						activeBtn.IsEnable = false;
						Log.Warn("designCostForm.HasRow = false. ID " + recipeRow.RecipePrice);
					}
				}
				else
				{
					activeBtn.IsEnable = false;
					Log.Warn("designCabinRecipeForm.HasRow = false. ID " + num);
				}
				lastLeftSeconds = (leftSeconds = 0f);
				if (cabinDataInfo.BackingLine == null || cabinDataInfo.BackingLine.Count == 0)
				{
					SetSkillUsingMode(usingState: false);
					return;
				}
				if (recipeRow.IsAvailable())
				{
					if (cabinDataInfo.BackingLine.ContainsKey(1))
					{
						if (cabinDataInfo.BackingLine[1].Count > 1)
						{
							lastLeftSeconds = (leftSeconds = cabinDataInfo.BackingLine[1][2]);
							leftTimeLabel.text = UICabinUtil.GetTimeStringFromSeconds((int)lastLeftSeconds);
						}
					}
					else
					{
						Log.Warn("cabinDataInfo.BackingLine.ContainsKey(1) = false");
					}
				}
				SetSkillUsingMode(leftSeconds > 0f);
			}
			else
			{
				Log.Warn("skillDataList.ContainsKey(BonusType.Exploration) = false. CabinRowID : " + cabinDataInfo.Row.Id);
				activeBtn.IsEnable = false;
			}
		}

		private void SetSkillUsingMode(bool usingState)
		{
			inActiveModeParantObj.SetGoActive(!usingState);
			activeModeParantObj.SetGoActive(usingState);
		}
	}
}
