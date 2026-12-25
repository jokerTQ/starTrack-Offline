using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Cabin.Bridge.SubUI;
using Game.Player.Airship;
using Game.Player.Level;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Bridge.Generic
{
	public class UIBridgeGenericInfo : UICabinSubUIBase
	{
		[SerializeField]
		private UILabel rankLabel;

		[SerializeField]
		private UIDoubleValueLabel cabinNumValue;

		[SerializeField]
		private UIDoubleValueLabel crewNumValue;

		[SerializeField]
		private UIDoubleValueLabel storageNumValue;

		[SerializeField]
		private UIDoubleValueLabel artifactNumValue;

		[SerializeField]
		private UIDoubleValueLabel packNumValue;

		[SerializeField]
		private UIDoubleValueLabel moraleNumValue;

		[SerializeField]
		private Transform uiGridTransf;

		[SerializeField]
		private UIGrid uiGrid;

		[SerializeField]
		private Transform craftTitleTransf;

		[SerializeField]
		private Transform campPointTransf;

		[SerializeField]
		private UISprite[] campSprites;

		[SerializeField]
		private UIScrollBar uiScrollBar;

		[SerializeField]
		private UIScrollView uiScrollView;

		[SerializeField]
		private UICabinLabelItem attrSampleLabel;

		[SerializeField]
		private UICabinLabelItem craftSamleLabel;

		private UICabinLabelItemMgr attrLabelItemMgr;

		private UICabinLabelItemMgr craftLabelItemMgr;

		public void Init()
		{
			InitBase();
			attrLabelItemMgr = new UICabinLabelItemMgr(attrSampleLabel, uiGridTransf);
			craftLabelItemMgr = new UICabinLabelItemMgr(craftSamleLabel, uiGridTransf);
		}

		public override void Show()
		{
			uiWidget.alpha = 1f;
			SetContent(null);
		}

		public override void SetContent(CabinDataInfo cabinDataInfo)
		{
			if (!base.IsShowing)
			{
				return;
			}
			rankLabel.text = SingletonBase<PlayerAirship>.Instance.ShipRank.ToString();
			Level uniqueLevel = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player);
			int enableUnlockNum = RTDesignUtil.CabinUnlockForm.GetEnableUnlockNum(uniqueLevel.Lv, SingletonBase<PlayerAirship>.Instance.ShipRank);
			cabinNumValue.SetValue(SingletonBase<PlayerAirship>.Instance.CabinList.Count, enableUnlockNum);
			if (!RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData.ContainsKey(SingletonBase<PlayerAirship>.Instance.ShipRank))
			{
				Log.Warn("RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData.ContainsKey = false. ID " + SingletonBase<PlayerAirship>.Instance.ShipRank);
				return;
			}
			R_DesignAirshipUpgradeRow r_DesignAirshipUpgradeRow = RTDesignUtil.AirshipUpgradeForm.LookupUpgradeData[SingletonBase<PlayerAirship>.Instance.ShipRank];
			SingletonBase<PlayerAirship>.Instance.CalculateBonus();
			Dictionary<BonusType, int> additionList = SingletonBase<PlayerAirship>.Instance.GetAdditionList();
			int num = 0;
			num = (additionList.ContainsKey(BonusType.AddCrewMax) ? additionList[BonusType.AddCrewMax] : 0);
			crewNumValue.SetValue(num, r_DesignAirshipUpgradeRow.CrewCount);
			num = (additionList.ContainsKey(BonusType.AddItemStorage) ? additionList[BonusType.AddItemStorage] : 0);
			storageNumValue.SetValue(num, r_DesignAirshipUpgradeRow.StorageCount);
			num = (additionList.ContainsKey(BonusType.RemainsStorage) ? additionList[BonusType.RemainsStorage] : 0);
			artifactNumValue.SetValue(num, r_DesignAirshipUpgradeRow.ConserveCount);
			num = (additionList.ContainsKey(BonusType.DungeonBackpack) ? additionList[BonusType.DungeonBackpack] : 0);
			packNumValue.SetValue(num, r_DesignAirshipUpgradeRow.BackpackConut);
			num = (additionList.ContainsKey(BonusType.Morale) ? additionList[BonusType.Morale] : 0);
			moraleNumValue.SetValue(num, r_DesignAirshipUpgradeRow.Morale);
			campPointTransf.parent = uiGridTransf;
			campPointTransf.localPosition = Vector3.zero;
			int rankNum = 0;
			if (additionList.ContainsKey(BonusType.Camp))
			{
				rankNum = additionList[BonusType.Camp];
			}
			UICabinUtil.SetSPriteByNum(rankNum, campSprites, "ui_cabin_toggle_checkmark", "ui_cabin_toggle");
			bool flag = false;
			attrLabelItemMgr.ClearAllLabelItems();
			if (additionList.ContainsKey(BonusType.Collection) && additionList[BonusType.Collection] > 0)
			{
				flag = true;
				SetBonusLabel(attrLabelItemMgr, 16, additionList[BonusType.Collection]);
			}
			craftLabelItemMgr.ClearAllLabelItems();
			craftTitleTransf.parent = uiGridTransf;
			craftTitleTransf.localScale = Vector3.one;
			if (additionList.ContainsKey(BonusType.BattleExp) && additionList[BonusType.BattleExp] > 0)
			{
				flag = true;
				SetBonusLabel(craftLabelItemMgr, 14, additionList[BonusType.BattleExp]);
			}
			if (additionList.ContainsKey(BonusType.Sepit) && additionList[BonusType.Sepit] >= 0)
			{
				flag = true;
				SetBonusLabel(craftLabelItemMgr, 15, additionList[BonusType.Sepit]);
			}
			List<int[]> explorationSkillList = SingletonBase<PlayerAirship>.Instance.GetExplorationSkillList();
			if (explorationSkillList.Count > 0)
			{
				flag = true;
				int num2 = 0;
				for (int i = 0; i < explorationSkillList.Count; i++)
				{
					if (!RTDesignUtil.CabinRecipeForm.HasRow(explorationSkillList[i][0]))
					{
						Log.Warn("RTDesignUtil.CabinRecipeForm.HasRow = false. ID : " + explorationSkillList[i][0]);
						continue;
					}
					num2 = RTDesignUtil.CabinRecipeForm.GetRow(explorationSkillList[i][0]).RecipeID[0];
					if (!RTDesignUtil.ExploratorySkillForm.HasRow(num2))
					{
						Log.Warn("RTDesignUtil.ExploratorySkillForm.HasRow = false. ID : " + num2);
						continue;
					}
					R_DesignExploratorySkillRow row = RTDesignUtil.ExploratorySkillForm.GetRow(num2);
					string text = RTDesignUtil.TextForm.GetText(row.Name);
					UICabinLabelItem newLabelItem = craftLabelItemMgr.GetNewLabelItem();
					newLabelItem.SetLebel(0, text);
					newLabelItem.SetLebel(1, $"{explorationSkillList[i][1].ToString()}%");
				}
			}
			if (!flag)
			{
				craftTitleTransf.localScale = Vector3.zero;
			}
			uiGrid.Reposition();
			uiScrollBar.value = 0f;
			uiScrollView.ResetPosition();
			GameObject go = uiScrollView.gameObject;
			go.SetGoActive(bActive: false);
			go.SetGoActive(bActive: true);
		}

		private void SetBonusLabel(UICabinLabelItemMgr labelItemMgr, int bonusKey, int bonusValue)
		{
			string empty = string.Empty;
			UICabinLabelItem newLabelItem = labelItemMgr.GetNewLabelItem();
			empty = RTDesignUtil.TextForm.GetText(801000 + bonusKey);
			empty = empty.Replace("{0}", string.Empty);
			if (empty.Contains("%"))
			{
				empty = empty.Replace("%", string.Empty);
				newLabelItem.SetLebel(1, $"{bonusValue}%");
			}
			else
			{
				newLabelItem.SetLebel(1, $"{bonusValue}");
			}
			newLabelItem.SetLebel(0, empty.Replace("{0}", string.Empty));
		}
	}
}
