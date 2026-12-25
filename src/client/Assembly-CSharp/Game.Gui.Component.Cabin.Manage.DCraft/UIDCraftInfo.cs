using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.AirshipSimulation.Bonus;
using Game.Common.Button;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Cabin.Components;
using Game.Gui.Component.Common.ProcessBar;
using Game.Player.Common;
using Game.Player.Currency;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.DCraft
{
	public class UIDCraftInfo : UICabinSubUIBase
	{
		public delegate void OnShow();

		private OnShow onShowCB;

		[SerializeField]
		private UILabel cabinNameLabel;

		[SerializeField]
		private UISprite[] rankSprites;

		[SerializeField]
		private UIMemberSlotCtrl memberSlotCtrl;

		[SerializeField]
		private UILabel processingSkillNameLabel;

		[SerializeField]
		private UIProcessBar processBar;

		[SerializeField]
		private UILabel durationTitleLabel;

		[SerializeField]
		private UILabel durationTimeLabel;

		[SerializeField]
		private UILabel costLabel;

		[SerializeField]
		private UILabel skillNameLabel;

		[SerializeField]
		private UILabel skillTriggerChanceLabel;

		[SerializeField]
		private UILabel skillDescriptionLabel;

		[SerializeField]
		private ConfirmBtn activeBtn;

		[SerializeField]
		private ConfirmBtn stopBtn;

		private R_DesignCabinRecipeRow recipeRow;

		private R_DesignCostRow costRow;

		public UIMemberSlotCtrl MemberSlotCtrl => memberSlotCtrl;

		public R_DesignCabinRecipeRow CurRecipeRow => recipeRow;

		public void Init()
		{
			InitBase();
			processBar.AddProcessDoneCB(CbOnProcessDone);
			processingSkillNameLabel.enabled = false;
			skillNameLabel.text = string.Empty;
			skillTriggerChanceLabel.text = string.Empty;
			skillDescriptionLabel.text = string.Empty;
			activeBtn.Init();
			stopBtn.Init();
			memberSlotCtrl.Init();
			memberSlotCtrl.AddSetSlotContentCB(CbRefrshContentWhenMemberChanged);
		}

		public override void Show()
		{
			base.Show();
			if (onShowCB != null)
			{
				onShowCB();
			}
		}

		public override void SetContent(CabinDataInfo cabinDataInfo)
		{
			base.SetContent(cabinDataInfo);
			if (base.IsShowing)
			{
				R_DesignCabinRow row = cabinDataInfo.Row;
				memberSlotCtrl.SetMaxSlotNum(row.PeopleLimit);
				StoreOriCrewListInCabin();
				SetCabinName(row);
				SetRank(row);
				SetCrew(cabinDataInfo);
				SetExploreSkillInfo(cabinDataInfo);
			}
		}

		public void UpdateProcessBar()
		{
			processBar.UpdateValue();
		}

		public bool HaveChangeMembers()
		{
			return memberSlotCtrl.HaveChangedMembers;
		}

		public int GetMemberCountInCabin()
		{
			return memberSlotCtrl.GetMembersCount();
		}

		public List<string> GetMemberUIDsInSlot()
		{
			return memberSlotCtrl.GetMemberUIDsInSlot();
		}

		public void AddOnClickMemberSlotCB(UIMemberSlot.OnClickSlotCB callback)
		{
			memberSlotCtrl.AddOnClickSlotCB(callback);
		}

		public void AddOnDoubleClickMemberSlotCB(Action callback)
		{
			memberSlotCtrl.AddOnDoubleClickSlotCB(callback);
		}

		public void AddOnShowCB(OnShow callback)
		{
			onShowCB = (OnShow)Delegate.Combine(onShowCB, callback);
		}

		public void AddOnClickActiveBtn(Action callback)
		{
			activeBtn.AddOnClickBtnCB(callback);
		}

		public void AddOnClickStopBtn(Action callback)
		{
			stopBtn.AddOnClickBtnCB(callback);
		}

		public void AddOnDragMemberSlotCB(Action callback)
		{
			memberSlotCtrl.AddOnDragCB(callback);
		}

		private void SetCabinName(R_DesignCabinRow cabinRow)
		{
			if (cabinRow.IsAvailable())
			{
				cabinNameLabel.text = cabinRow.CabinNameString;
			}
			else
			{
				Log.Warn("cabinRow = null");
			}
		}

		private void SetRank(R_DesignCabinRow row)
		{
			UICabinUtil.SetCabinRank(RTDesignUtil.CabinForm, row, rankSprites);
		}

		private void SetCrew(CabinDataInfo cabinDataInfo)
		{
			memberSlotCtrl.SetContent(cabinDataInfo);
		}

		private void SetExploreSkillInfo(CabinDataInfo cabinDataInfo)
		{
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
					return;
				}
				R_DesignExploratorySkillRow exploreSkillRow = UICabinUtil.GetExploreSkillRow(num);
				skillNameLabel.text = RTDesignUtil.TextForm.GetText(exploreSkillRow.Name);
				skillTriggerChanceLabel.text = explorationSkillList[BonusType.Exploration][1].ToString();
				skillDescriptionLabel.text = RTDesignUtil.TextForm.GetText(exploreSkillRow.Note).Replace("\\n", "\n");
				recipeRow = default(R_DesignCabinRecipeRow);
				costRow = default(R_DesignCostRow);
				if (RTDesignUtil.CabinRecipeForm.HasRow(num))
				{
					recipeRow = RTDesignUtil.CabinRecipeForm.GetRow(num);
					durationTimeLabel.text = UICabinUtil.GetTimeStringFromMinutes(recipeRow.RecipeTime);
					if (RTDesignUtil.CostForm.HasRow(recipeRow.RecipePrice))
					{
						costRow = RTDesignUtil.CostForm.GetRow(recipeRow.RecipePrice);
						for (int i = 0; i < costRow.CurrType.Length; i++)
						{
							if (costRow.CurrType[i] == 16)
							{
								if (SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira) < costRow.CurrAmount[i])
								{
									costLabel.text = $"[FF0000]{costRow.CurrAmount[i]}[-]";
								}
								else
								{
									costLabel.text = costRow.CurrAmount[i].ToString();
								}
								break;
							}
						}
					}
					else
					{
						Log.Warn("RTDesignUtil.CostForm.HasRow = false. ID " + recipeRow.RecipePrice);
					}
				}
				else
				{
					Log.Warn("RTDesignUtil.CabinRecipeForm.HasRow = false. ID " + num);
				}
				bool flag = false;
				if (cabinDataInfo.BackingLine == null || cabinDataInfo.BackingLine.Count == 0)
				{
					flag = false;
				}
				else if (recipeRow.IsAvailable())
				{
					float num2 = 0f;
					if (cabinDataInfo.BackingLine.ContainsKey(1))
					{
						if (cabinDataInfo.BackingLine[1].Count > 1)
						{
							num2 = cabinDataInfo.BackingLine[1][2];
							if (num2 > 0f)
							{
								flag = true;
							}
						}
					}
					else
					{
						Log.Warn("cabinDataInfo.BackingLine.ContainsKey(1) = false");
					}
					SetProcessBar(skillNameLabel.text, num2, recipeRow.RecipeTime * 60);
				}
				SetProcessEnable(flag);
				if (!costRow.IsAvailable())
				{
					activeBtn.IsEnable = false;
					stopBtn.IsEnable = false;
				}
				else if (flag)
				{
					activeBtn.IsEnable = false;
					stopBtn.IsEnable = true;
				}
				else if (!SingletonBase<CostHandler>.Instance.IsCurrencyEnough(costRow.Id))
				{
					activeBtn.IsEnable = false;
					stopBtn.IsEnable = false;
				}
				else
				{
					activeBtn.IsEnable = true;
					stopBtn.IsEnable = false;
				}
			}
			else
			{
				Log.Warn("skillDataList.ContainsKey(BonusType.Exploration) = false");
			}
		}

		private void SetProcessEnable(bool enableState)
		{
			processBar.SetEnableState(enableState);
			processingSkillNameLabel.enabled = enableState;
			if (enableState)
			{
				durationTitleLabel.color = Color.white;
				return;
			}
			processBar.SetValue(0f, 1f);
			durationTitleLabel.color = Color.gray;
		}

		private void SetProcessBar(string skillName, float leftSeconds, float totalSeconds)
		{
			processingSkillNameLabel.enabled = true;
			processingSkillNameLabel.text = skillName;
			processBar.SetValue(leftSeconds, totalSeconds);
		}

		private void CbOnProcessDone()
		{
			SetProcessEnable(enableState: false);
			bool isEnable = SingletonBase<CostHandler>.Instance.IsCurrencyEnough(costRow.Id);
			activeBtn.IsEnable = isEnable;
			stopBtn.IsEnable = false;
		}

		private void CbRefrshContentWhenMemberChanged(UIMemberSlot uiMemberSlot)
		{
			cabinDataInfo.CrewList.Clear();
			if (memberSlotCtrl.GetMembersCount() > 0)
			{
				SetCrewListInCabin(memberSlotCtrl.GetMemberUIDsInSlot());
			}
			SetExploreSkillInfo(cabinDataInfo);
			SetCrewListInCabin(oriCrewList);
		}
	}
}
