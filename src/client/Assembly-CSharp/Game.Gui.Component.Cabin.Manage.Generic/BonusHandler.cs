using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.AirshipSimulation.Bonus;
using Game.Design;
using Game.Gui.Component.Cabin.Components;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Generic
{
	public class BonusHandler : MonoBehaviour
	{
		[SerializeField]
		private UIRequirmentLabel[] bonusItems;

		private R_DesignCabinRow cabinRow;

		private int maxBonusNum;

		public void Init()
		{
			maxBonusNum = bonusItems.Length;
			for (int i = 0; i < maxBonusNum; i++)
			{
				bonusItems[i].Init();
			}
		}

		public void SetContent(R_DesignCabinRow cabinRow, CabinDataInfo cabinDataInfo)
		{
			Dictionary<BonusType, int> dictionary = new Dictionary<BonusType, int>(BonusTypeComparer.CommInst);
			Dictionary<BonusType, int[]> dictionary2 = new Dictionary<BonusType, int[]>(BonusTypeComparer.CommInst);
			if (cabinDataInfo != null)
			{
				cabinRow = cabinDataInfo.Row;
				CabinFinalBonusCalculator cabinFinalBonusCalculator = new CabinFinalBonusCalculator();
				cabinFinalBonusCalculator.Calculate(cabinDataInfo);
				dictionary = cabinFinalBonusCalculator.GetBonusList();
				dictionary2 = cabinFinalBonusCalculator.GetExplorationSkillList();
			}
			for (int i = 0; i < maxBonusNum; i++)
			{
				bonusItems[i].Hide();
			}
			int num = 0;
			using (Dictionary<int, CabinAdditionDataValue>.Enumerator enumerator = cabinRow.AdditionValueMap.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (num >= maxBonusNum)
					{
						Log.Warn("cabinRow.AdditionValueMap.Count > 5" + cabinRow.AdditionValueMap.Count);
						break;
					}
					KeyValuePair<int, CabinAdditionDataValue> current = enumerator.Current;
					if (current.Value.AdditionType <= 0)
					{
						continue;
					}
					string maxBonus = GetMaxBonus(current.Value.DescText, cabinRow, current.Value.AdditionType, current.Key);
					BonusType additionType = (BonusType)current.Value.AdditionType;
					if (additionType == BonusType.Exploration)
					{
						string exploreSkillName = UICabinUtil.GetExploreSkillName(current.Value.Values[0]);
						int num2 = 0;
						if (dictionary2.ContainsKey(BonusType.Exploration))
						{
							num2 = dictionary2[BonusType.Exploration][1];
						}
						else if (current.Value.Values.Length >= 2)
						{
							num2 = current.Value.Values[1];
						}
						else
						{
							Log.Warn("AdditionValueMap not contain addition_v2 when type is BonusType.Exploration");
						}
						bonusItems[num].SetText(GetBonusGtr(maxBonus, $"[00FF00] {exploreSkillName} [-]", $"[00FF00] {num2}% [-]"));
						continue;
					}
					if (cabinDataInfo != null)
					{
						if (dictionary.ContainsKey(additionType))
						{
							if (additionType == BonusType.Sepit)
							{
								bonusItems[num].SetText(GetBonusGtr(maxBonus, $" {dictionary[additionType]}"));
								num++;
							}
							else if (dictionary[additionType] > 0)
							{
								switch (additionType)
								{
								case BonusType.Repice:
									bonusItems[num].SetText(GetBonusGtr(maxBonus, $" {dictionary[additionType] - current.Value.Values[1]}"));
									num++;
									break;
								case BonusType.Production:
									bonusItems[num].SetText(GetBonusGtr(maxBonus, $" {dictionary[additionType] + 1}"));
									num++;
									break;
								default:
									bonusItems[num].SetText(GetBonusGtr(maxBonus, $" {dictionary[additionType]}"));
									num++;
									break;
								}
							}
						}
						else
						{
							Log.Warn("bonusDataDic.ContainsKey = false. Key " + additionType);
							bonusItems[num].SetText(string.Format(maxBonus, " 0", string.Empty));
							num++;
						}
						continue;
					}
					switch (additionType)
					{
					case BonusType.Repice:
						bonusItems[num].SetText(GetBonusGtr(maxBonus, $" {current.Value.Values[0] - current.Value.Values[1]}"));
						num++;
						break;
					default:
						if (current.Value.AdditionType != 15)
						{
							if (additionType == BonusType.Production)
							{
								bonusItems[num].SetText(GetBonusGtr(maxBonus, $" {current.Value.Values[0] + 1}"));
								num++;
							}
							else if (current.Value.Values[0] > 0)
							{
								bonusItems[num].SetText(GetBonusGtr(maxBonus, $" {current.Value.Values[0]}"));
								num++;
							}
							break;
						}
						goto case BonusType.BattleExp;
					case BonusType.BattleExp:
						if (current.Value.Values[1] > 0)
						{
							bonusItems[num].SetText(GetBonusGtr(maxBonus, $" {current.Value.Values[1]}"));
							num++;
						}
						break;
					}
				}
			}
		}

		private string GetBonusGtr(string descText, string para0Str, string para1Str = null)
		{
			if (descText.Contains("{0}"))
			{
				return string.Format(descText, para0Str, para1Str);
			}
			return descText;
		}

		private string GetMaxBonus(string descText, R_DesignCabinRow cabinRow, int bonusType, int valueMap)
		{
			string text = RTDesignUtil.TextForm.GetText(801000);
			int num = ((bonusType != 12) ? cabinRow.AdditionLimitLookUp[bonusType] : (cabinRow.AdditionLimitLookUp[bonusType] - cabinRow.AdditionValueMap[valueMap].Values[1]));
			text = string.Format(text, num);
			return $"{descText} {text}";
		}
	}
}
