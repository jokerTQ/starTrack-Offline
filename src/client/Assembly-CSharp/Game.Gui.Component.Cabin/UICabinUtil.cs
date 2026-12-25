using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.AirshipSimulation.Bonus;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Util;
using Game.Design;
using Game.Gui.Component.Cabin.Bridge.SubUI;
using Game.Gui.Component.Cabin.Components;
using Game.Gui.Panel;
using Game.Gui.Panel.Production;
using Game.Player.Airship;
using Game.Player.Backpack;
using Game.Player.Currency;
using Game.Player.Expedition;
using Game.Res.Atlas;
using TitanUtil;

namespace Game.Gui.Component.Cabin
{
	public class UICabinUtil
	{
		public static void SetAirshipUpgradeAttrLabel(UICabinLabelItemMgr attriLabelMgr, R_DesignAirshipUpgradeRow newAirshipUpgradeRow, R_DesignAirshipUpgradeRow oldAirshipUpgradeRow)
		{
			attriLabelMgr.ClearAllLabelItems();
			if (newAirshipUpgradeRow.CrewCount > 0)
			{
				string empty = string.Empty;
				empty = ((!oldAirshipUpgradeRow.IsAvailable()) ? GetBonusValueText(RTDesignUtil.TextForm.GetText(801001), 0, newAirshipUpgradeRow.CrewCount) : GetBonusValueText(RTDesignUtil.TextForm.GetText(801001), oldAirshipUpgradeRow.CrewCount, newAirshipUpgradeRow.CrewCount));
				if (!string.IsNullOrEmpty(empty))
				{
					UICabinLabelItem newLabelItem = attriLabelMgr.GetNewLabelItem();
					newLabelItem.SetLebel(0, empty);
				}
			}
			if (newAirshipUpgradeRow.StorageCount > 0)
			{
				string empty2 = string.Empty;
				empty2 = ((!oldAirshipUpgradeRow.IsAvailable()) ? GetBonusValueText(RTDesignUtil.TextForm.GetText(801002), 0, newAirshipUpgradeRow.StorageCount) : GetBonusValueText(RTDesignUtil.TextForm.GetText(801002), oldAirshipUpgradeRow.StorageCount, newAirshipUpgradeRow.StorageCount));
				if (!string.IsNullOrEmpty(empty2))
				{
					UICabinLabelItem newLabelItem2 = attriLabelMgr.GetNewLabelItem();
					newLabelItem2.SetLebel(0, empty2);
				}
			}
			if (newAirshipUpgradeRow.ConserveCount > 0)
			{
				string empty3 = string.Empty;
				empty3 = ((!oldAirshipUpgradeRow.IsAvailable()) ? GetBonusValueText(RTDesignUtil.TextForm.GetText(801003), 0, newAirshipUpgradeRow.ConserveCount) : GetBonusValueText(RTDesignUtil.TextForm.GetText(801003), oldAirshipUpgradeRow.ConserveCount, newAirshipUpgradeRow.ConserveCount));
				if (!string.IsNullOrEmpty(empty3))
				{
					UICabinLabelItem newLabelItem3 = attriLabelMgr.GetNewLabelItem();
					newLabelItem3.SetLebel(0, empty3);
				}
			}
			if (newAirshipUpgradeRow.BackpackConut > 0)
			{
				string empty4 = string.Empty;
				empty4 = ((!oldAirshipUpgradeRow.IsAvailable()) ? GetBonusValueText(RTDesignUtil.TextForm.GetText(801004), 0, newAirshipUpgradeRow.BackpackConut) : GetBonusValueText(RTDesignUtil.TextForm.GetText(801004), oldAirshipUpgradeRow.BackpackConut, newAirshipUpgradeRow.BackpackConut));
				if (!string.IsNullOrEmpty(empty4))
				{
					UICabinLabelItem newLabelItem4 = attriLabelMgr.GetNewLabelItem();
					newLabelItem4.SetLebel(0, empty4);
				}
			}
			if (newAirshipUpgradeRow.Morale > 0)
			{
				string empty5 = string.Empty;
				empty5 = ((!oldAirshipUpgradeRow.IsAvailable()) ? GetBonusValueText(RTDesignUtil.TextForm.GetText(801005), 0, newAirshipUpgradeRow.Morale) : GetBonusValueText(RTDesignUtil.TextForm.GetText(801005), oldAirshipUpgradeRow.Morale, newAirshipUpgradeRow.Morale));
				if (!string.IsNullOrEmpty(empty5))
				{
					UICabinLabelItem newLabelItem5 = attriLabelMgr.GetNewLabelItem();
					newLabelItem5.SetLebel(0, empty5);
				}
			}
		}

		public static void SetCabinRank(R_DesignCabinForm designCabinForm, R_DesignCabinRow cabinRow, UISprite[] rankSprites)
		{
			if (cabinRow.IsAvailable())
			{
				int maxRank = designCabinForm.GetMaxRank(cabinRow.OriginID);
				for (int i = 0; i < rankSprites.Length; i++)
				{
					rankSprites[i].enabled = i < maxRank;
				}
				SetSPriteByNum(cabinRow.CabinRank, rankSprites, "sprite_RatingStar", "sprite_RatingSlot");
			}
			else
			{
				SetSPriteByNum(0, rankSprites, "sprite_RatingStar", "sprite_RatingSlot");
			}
		}

		public static void SetRank(int rankNum, UISprite[] rankSprites)
		{
			SetSPriteByNum(rankNum, rankSprites, "sprite_RatingStar", "sprite_RatingSlot");
		}

		public static void SetSPriteByNum(int rankNum, UISprite[] rankSprites, string enableSpriteName, string disableSpriteName)
		{
			for (int i = 0; i < rankSprites.Length; i++)
			{
				if (i < rankNum)
				{
					rankSprites[i].spriteName = enableSpriteName;
				}
				else
				{
					rankSprites[i].spriteName = disableSpriteName;
				}
			}
		}

		public static int GetPlayerCabinOwnCount(int cabinOrignalID)
		{
			int num = 0;
			R_DesignCabinRow r_DesignCabinRow = default(R_DesignCabinRow);
			using (Dictionary<int, CabinDataInfo>.Enumerator enumerator = SingletonBase<PlayerAirship>.Instance.CabinList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value != null)
					{
						r_DesignCabinRow = enumerator.Current.Value.Row;
						if (r_DesignCabinRow.IsAvailable() && r_DesignCabinRow.OriginID == cabinOrignalID)
						{
							num++;
						}
					}
				}
			}
			foreach (KeyValuePair<int, CabinDataInfo> item in SingletonBase<PlayerAirship>.Instance.CabinStorage)
			{
				r_DesignCabinRow = item.Value.Row;
				if (r_DesignCabinRow.IsAvailable() && r_DesignCabinRow.OriginID == cabinOrignalID)
				{
					num++;
				}
			}
			return num;
		}

		public static bool ProcessCostLabels(UIRequirmentLabel[] costlabels, R_DesignCostRow designCostRow, int scaleValue = 1)
		{
			string empty = string.Empty;
			int num = 0;
			long num2 = 0L;
			int num3 = costlabels.Length;
			int num4 = 0;
			bool flag = true;
			for (int i = 0; i < designCostRow.CurrType.Length; i++)
			{
				if (designCostRow.CurrType[i] > 0)
				{
					empty = CurrencyUtil.GetCurrencyName((CurrencyType)designCostRow.CurrType[i]);
					num = designCostRow.CurrAmount[i] * scaleValue;
					num2 = SingletonBase<PlayerCurrency>.Instance.Balance((CurrencyType)designCostRow.CurrType[i]);
					if (flag)
					{
						flag = num <= num2;
					}
					if (num4 < num3)
					{
						CurrencyType currencyType = (CurrencyType)designCostRow.CurrType[i];
						costlabels[num4].SetCurrencyIcon(currencyType);
						costlabels[num4].SetText(empty, num, SingletonBase<PlayerCurrency>.Instance.Balance(currencyType));
						num4++;
					}
					else
					{
						Log.Warn("number of currency type out of range. designCostRow ID : " + designCostRow.Id);
					}
				}
			}
			bool flag2 = true;
			for (int j = 0; j < designCostRow.ItemId.Length; j++)
			{
				if (designCostRow.ItemId[j] <= 0)
				{
					continue;
				}
				R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(designCostRow.ItemId[j]);
				if (row.IsAvailable())
				{
					empty = row.ItemName;
					num = designCostRow.ItemAmount[j] * scaleValue;
					num2 = SingletonBase<PlayerBackpack>.Instance.GetItemCount(row.Id);
					if (flag2)
					{
						flag2 = num <= num2;
					}
					if (num4 < num3)
					{
						costlabels[num4].SetItemIcon(row.Icon);
						costlabels[num4].SetText(empty, num, SingletonBase<PlayerBackpack>.Instance.GetItemCount(row.Id), row.Id);
						num4++;
					}
					else
					{
						Log.Warn("number of item type out of range. designCostRow ID : " + designCostRow.Id);
					}
				}
			}
			for (int k = 0; k < num3; k++)
			{
				if (k >= num4)
				{
					costlabels[k].Hide();
				}
			}
			return flag && flag2;
		}

		public static R_DesignCabinRecipeRow SetRecipeItemTitle(int recipeID, UILabel nameLabel, UISprite itemIconSprite)
		{
			R_DesignCabinRecipeRow result = default(R_DesignCabinRecipeRow);
			string text = string.Empty;
			if (RTDesignUtil.CabinRecipeForm.HasRow(recipeID))
			{
				result = RTDesignUtil.CabinRecipeForm.GetRow(recipeID);
				if (!string.IsNullOrEmpty(result.TitleStr))
				{
					text = result.TitleStr;
				}
				if (result.RecipeType != 12 && result.RecipeType != 14)
				{
					if (RTDesignUtil.ItemForm.HasRow(result.RecipeID[0]))
					{
						R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(result.RecipeID[0]);
						if (itemIconSprite != null)
						{
							AtlasUtil.LoadAtlas(row.Icon, itemIconSprite, LoadAtlasOptions.MakePixelPerfect, null, 25);
						}
						if (string.IsNullOrEmpty(text))
						{
							text = row.ItemName;
						}
					}
				}
				else if (itemIconSprite != null)
				{
					CurrencyUtil.SetCurrencySprite((CurrencyType)result.RecipeID[0], itemIconSprite, LoadAtlasOptions.MakePixelPerfect, 25);
				}
			}
			else
			{
				Log.Warn("RTDesignUtil.CabinRecipeForm.HasRow = false. ID : " + recipeID);
			}
			nameLabel.text = text;
			return result;
		}

		public static int GetRecipeItem(int itemCount, R_DesignCabinRecipeRow recipeRow, ref bool isAp)
		{
			if (!recipeRow.IsAvailable())
			{
				Log.Warn("recipeRow is NOT available");
				return 0;
			}
			if (recipeRow.RecipeAp != 0)
			{
				isAp = true;
				return itemCount * recipeRow.RecipeAp;
			}
			isAp = false;
			return itemCount * recipeRow.RecipeBc;
		}

		public static bool IsHasteEnable(R_DesignCabinRecipeRow recipeRow)
		{
			bool result = true;
			if (recipeRow.RecipeAp == 0 && recipeRow.RecipeBc == 0)
			{
				result = false;
			}
			return result;
		}

		public static int GetNowTimeRequireNum(int originalApRequireNum, int leftTime, int totalTime)
		{
			double value = (double)leftTime / (double)totalTime * (double)originalApRequireNum;
			value = Math.Round(value, MidpointRounding.AwayFromZero);
			if (value <= 0.0)
			{
				value = 0.0;
				if (leftTime > 0)
				{
					value = 1.0;
				}
			}
			return (int)value;
		}

		public static string GetExploreSkillName(int recipeRowID)
		{
			string result = string.Empty;
			R_DesignExploratorySkillRow exploreSkillRow = GetExploreSkillRow(recipeRowID);
			if (exploreSkillRow.IsAvailable())
			{
				result = RTDesignUtil.TextForm.GetText(exploreSkillRow.Name);
			}
			return result;
		}

		public static R_DesignExploratorySkillRow GetExploreSkillRow(int recipeRowID)
		{
			R_DesignExploratorySkillRow result = default(R_DesignExploratorySkillRow);
			if (!RTDesignUtil.CabinRecipeForm.HasRow(recipeRowID))
			{
				Log.Warn("designCabinRecipeForm.HasRow = false. ID : " + recipeRowID);
			}
			else
			{
				R_DesignCabinRecipeRow row = RTDesignUtil.CabinRecipeForm.GetRow(recipeRowID);
				if (!RTDesignUtil.ExploratorySkillForm.HasRow(row.RecipeID[0]))
				{
					Log.Warn("RTDesignUtil.ExploratorySkillForm.HasRow = false. ID : " + row.RecipeID[0]);
				}
				else
				{
					result = RTDesignUtil.ExploratorySkillForm.GetRow(row.RecipeID[0]);
				}
			}
			return result;
		}

		public static string GetTimeStringFromMinutes(int minutes)
		{
			if (minutes == 0)
			{
				return "00:00:00";
			}
			int num = minutes % 60;
			string arg = ((num >= 10) ? num.ToString() : ("0" + num));
			int num2 = minutes / 60;
			string arg2 = ((num2 >= 10) ? num2.ToString() : ("0" + num2));
			return $"{arg2}:{arg}:00";
		}

		public static string GetTimeStringFromSeconds(int totalSeconds)
		{
			if (totalSeconds <= 0)
			{
				return "00:00:00";
			}
			int num = totalSeconds % 60;
			string arg = ((num >= 10) ? num.ToString() : ("0" + num));
			int num2 = totalSeconds / 60 % 60;
			string arg2 = ((num2 >= 10) ? num2.ToString() : ("0" + num2));
			int num3 = totalSeconds / 3600;
			string arg3 = ((num3 >= 10) ? num3.ToString() : ("0" + num3));
			return $"{arg3}:{arg2}:{arg}";
		}

		public static void ShowProductResult(Dictionary<int, int> resultItemDataDic, R_DesignCabinRecipeRow recipeRow, int productType)
		{
			if (resultItemDataDic == null)
			{
				Log.Warn("resultItemDataDic == null");
				return;
			}
			if (!recipeRow.IsAvailable())
			{
				Log.Warn("recipeRow is NOT available!");
				return;
			}
			SingletonBase<PanelManager>.Instance.LaunchPanel("panel_production_result", PanelAnchor.Center, delegate
			{
				PanelProductionResult panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelProductionResult>();
				List<bool> isBigSuccessList = CheckProductionIsBigSuccess(recipeRow.Id, resultItemDataDic);
				panel.SetContent(resultItemDataDic, isBigSuccessList, productType);
				panel.Show();
			}, PanelControlOption.ActivePanel);
		}

		public static void CaculateBonusOfCabin(CabinDataInfo cabinDataInfo)
		{
			CabinFinalBonusCalculator cabinFinalBonusCalculator = new CabinFinalBonusCalculator();
			cabinFinalBonusCalculator.Calculate(cabinDataInfo);
		}

		public static bool IsCabinProducting(CabinDataInfo cabinInfo)
		{
			int num = 0;
			for (int i = 0; i < cabinInfo.ProduceLine.Count; i++)
			{
				num = i + 1;
				if (cabinInfo.ProduceLine.ContainsKey(num))
				{
					List<int> list = cabinInfo.ProduceLine[num];
					if (list.Count > 0 && list[2] > 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		public static bool IsWaitingHarvest(CabinDataInfo cabinInfo)
		{
			int num = 0;
			for (int i = 0; i < cabinInfo.ProduceLine.Count; i++)
			{
				num = i + 1;
				if (cabinInfo.ProduceLine.ContainsKey(num))
				{
					List<int> list = cabinInfo.ProduceLine[num];
					if (list.Count > 0 && list[2] == 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		public static bool IsCabinBacking(CabinDataInfo cabinInfo)
		{
			if (cabinInfo.BackingLine.ContainsKey(1) && cabinInfo.BackingLine[1].Count > 1 && cabinInfo.BackingLine[1][2] > 0)
			{
				return true;
			}
			return false;
		}

		public static bool IsCabinExploring(CabinDataInfo cabinInfo)
		{
			uint slotID = (uint)cabinInfo.SlotID;
			if (SingletonBase<PlayerExpedition>.Instance.Tasks.ContainsKey(slotID))
			{
				int expeditionLeftSeconds = GetExpeditionLeftSeconds(SingletonBase<PlayerExpedition>.Instance.Tasks[slotID]);
				return expeditionLeftSeconds > 0;
			}
			return false;
		}

		public static CabinDataInfo GetCabinDataInfoByRoleUID(string uID)
		{
			int crewLocation = SingletonBase<PlayerAirship>.Instance.GetCrewLocation(uID);
			if (crewLocation <= 0)
			{
				return null;
			}
			return SingletonBase<PlayerAirship>.Instance.CabinList[crewLocation];
		}

		public static int GetExpeditionLeftSeconds(Expedition expeditionData)
		{
			double current = EpochTime.Current;
			double num = expeditionData.EndTime;
			return (int)(num - current);
		}

		public static void DoExpeditionReport(int cabinSlotID, Action finishCB)
		{
			SingletonBase<PanelManager>.Instance.LaunchPanel("panel_explore_report", PanelAnchor.Center, delegate
			{
				PanelExpeditionReport panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelExpeditionReport>();
				panel.Hide();
				panel.CheckExpeditionReport((uint)cabinSlotID, finishCB);
			}, PanelControlOption.ActivePanel);
		}

		public static string GetBonusExplorationSkillText(string skillName, string descTest, int curValue, int nextValue)
		{
			string text = null;
			int num = nextValue - curValue;
			if (num > 0)
			{
				return string.Format("[00FF00]" + descTest + "[-]", $" {skillName} ", $" +{num}%");
			}
			if (num == 0)
			{
				return string.Empty;
			}
			return string.Format("[FF0000]" + descTest + "[-]", $" {skillName} ", $" -{num * -1}%");
		}

		public static string GetBonusValueText(string descTest, int curValue, int nextValue)
		{
			string text = null;
			int num = nextValue - curValue;
			if (num > 0)
			{
				return string.Format("[00FF00]" + descTest + "[-]", $" +{num}", string.Empty);
			}
			if (num == 0)
			{
				return string.Empty;
			}
			return string.Format("[FF0000]" + descTest + "[-]", $" -{num * -1}", string.Empty);
		}

		public static List<bool> CheckProductionIsBigSuccess(int recipeRowID, Dictionary<int, int> resultItemDataDic)
		{
			if (!RTDesignUtil.CabinRecipeForm.HasRow(recipeRowID))
			{
				Log.Warn("RTDesignUtil.CabinRecipeForm.HasRow(recipeRowID) = false. recipeRowID : " + recipeRowID);
				return null;
			}
			R_DesignCabinRecipeRow row = RTDesignUtil.CabinRecipeForm.GetRow(recipeRowID);
			List<bool> list = new List<bool>();
			int num = 0;
			for (int i = 0; i < row.RecipeID.Length; i++)
			{
				if (row.RecipeID[i] != 0)
				{
					num++;
				}
			}
			int num2 = 0;
			foreach (int key in resultItemDataDic.Keys)
			{
				for (num2 = 0; num2 < row.RecipeID.Length; num2++)
				{
					if (row.RecipeID[num2] == key)
					{
						if (num2 < row.RecipeRate.Length)
						{
							list.Add((float)(row.RecipeRate[num2] * num) * 0.01f <= 0.8f);
						}
						else
						{
							Log.Warn("index < recipeRow.RecipeRate.Length. recipeRowID : " + recipeRowID);
						}
					}
				}
			}
			if (resultItemDataDic.Count > list.Count)
			{
				Log.Warn("resultItemDataDic.Count != isBigSuccessList.Count");
				int num3 = resultItemDataDic.Count - list.Count;
				for (int j = 0; j < num3; j++)
				{
					list.Add(item: false);
				}
			}
			return list;
		}

		public static List<R_DesignCabinRecipeRow> GetTotalRecipeOfCabin(CabinDataInfo cabinDataInfo, Dictionary<BonusType, int> bonusDataDic)
		{
			List<R_DesignCabinRecipeRow> list = new List<R_DesignCabinRecipeRow>();
			R_DesignCabinRow row = cabinDataInfo.Row;
			List<int> recipeIDListByOriginalID = RTDesignUtil.CabinForm.GetRecipeIDListByOriginalID(row.OriginID, row.CabinRank);
			for (int i = 0; i < recipeIDListByOriginalID.Count; i++)
			{
				list.AddRange(RTDesignUtil.CabinRecipeForm.GetRecipeByGroup(recipeIDListByOriginalID[i]));
			}
			foreach (int key in cabinDataInfo.UnLockTechList.Keys)
			{
				if (!RTDesignUtil.CabinTechForm.HasRow(key))
				{
					Log.Warn("RTDesignUtil.CabinTechForm.HasRow = false. techRowID : " + key);
					continue;
				}
				R_DesignCabinTechRow row2 = RTDesignUtil.CabinTechForm.GetRow(key);
				if (row2.TechRecipe != 0)
				{
					List<R_DesignCabinRecipeRow> recipeByGroup = RTDesignUtil.CabinRecipeForm.GetRecipeByGroup(row2.TechRecipe);
					if (recipeByGroup.Count > 0)
					{
						list.AddRange(recipeByGroup);
					}
				}
			}
			if (bonusDataDic == null)
			{
				CabinFinalBonusCalculator cabinFinalBonusCalculator = new CabinFinalBonusCalculator();
				cabinFinalBonusCalculator.Calculate(cabinDataInfo);
				bonusDataDic = cabinFinalBonusCalculator.GetBonusList();
			}
			if (bonusDataDic.ContainsKey(BonusType.Repice))
			{
				int groupID = bonusDataDic[BonusType.Repice];
				List<R_DesignCabinRecipeRow> recipeByGroup = RTDesignUtil.CabinRecipeForm.GetRecipeByGroup(groupID);
				if (recipeByGroup.Count > 0)
				{
					list.AddRange(recipeByGroup);
				}
			}
			return list;
		}
	}
}
