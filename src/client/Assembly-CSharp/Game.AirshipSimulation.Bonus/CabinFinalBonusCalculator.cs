using System.Collections.Generic;
using Game.AirshipSimulation.Formula;
using Game.Core.Common;
using Game.Player.Airship;

namespace Game.AirshipSimulation.Bonus
{
	public class CabinFinalBonusCalculator
	{
		private Dictionary<BonusType, int> _allBonusList;

		private List<int[]> _allExplorationSkillList;

		private Dictionary<BonusType, int> _bonusList;

		private Dictionary<BonusType, int[]> _explorationSkillList;

		private Dictionary<int, int> _allBattleSkillList;

		public void Reset()
		{
			if (_allBonusList != null)
			{
				_allBonusList.Clear();
			}
			if (_allExplorationSkillList != null)
			{
				_allExplorationSkillList.Clear();
			}
			if (_bonusList != null)
			{
				_bonusList.Clear();
			}
			if (_explorationSkillList != null)
			{
				_explorationSkillList.Clear();
			}
			if (_allBattleSkillList != null)
			{
				_allBattleSkillList.Clear();
			}
		}

		public void PreCalculateAddCrewBonus(CabinDataInfo data, string newRole, string oldRle = "")
		{
			if (string.IsNullOrEmpty(oldRle))
			{
				data.CrewList.Add(newRole, value: true);
				Calculate(data);
				data.CrewList.Remove(newRole);
			}
			else
			{
				data.CrewList.Remove(oldRle);
				data.CrewList.Add(newRole, value: true);
				Calculate(data);
				data.CrewList.Remove(newRole);
				data.CrewList.Add(oldRle, value: true);
			}
		}

		public void Calculate(CabinDataInfo data)
		{
			Dictionary<int, Dictionary<BonusType, int[]>> afterModValues = data.GetAfterModValues();
			_bonusList = new Dictionary<BonusType, int>(BonusTypeComparer.CommInst);
			_explorationSkillList = new Dictionary<BonusType, int[]>(BonusTypeComparer.CommInst);
			data.ProduceLineCount = 1;
			using (Dictionary<int, Dictionary<BonusType, int[]>>.ValueCollection.Enumerator enumerator = afterModValues.Values.GetEnumerator())
			{
				Dictionary<BonusType, int[]> dictionary = null;
				while (enumerator.MoveNext())
				{
					dictionary = enumerator.Current;
					foreach (BonusType key3 in dictionary.Keys)
					{
						if (key3 == (BonusType)0)
						{
							continue;
						}
						int num = CabinFormulaSelector.GetFinalModFormula((int)key3)?.Invoke(dictionary[key3]) ?? 0;
						int num2 = data.Row.AdditionLimitLookUp[(int)key3];
						if (num > num2)
						{
							num = num2;
						}
						switch (key3)
						{
						case BonusType.Exploration:
							if (num != 0)
							{
								dictionary[key3][2] = num;
							}
							_explorationSkillList.Add(key3, dictionary[key3]);
							continue;
						case BonusType.Production:
							data.ProduceLineCount += num;
							break;
						}
						switch (key3)
						{
						case BonusType.BattleExp:
							dictionary[key3][1] = num;
							break;
						case BonusType.Sepit:
							dictionary[key3][1] = num;
							break;
						}
						if (_bonusList.ContainsKey(key3))
						{
							Dictionary<BonusType, int> bonusList;
							Dictionary<BonusType, int> dictionary2 = (bonusList = _bonusList);
							BonusType key;
							BonusType key2 = (key = key3);
							int num3 = bonusList[key];
							dictionary2[key2] = num3 + num;
						}
						else
						{
							_bonusList.Add(key3, num);
						}
					}
				}
			}
		}

		public void CalculateAll()
		{
			_allBonusList = new Dictionary<BonusType, int>(BonusTypeComparer.CommInst);
			_allExplorationSkillList = new List<int[]>();
			_allBattleSkillList = new Dictionary<int, int>();
			using (Dictionary<int, CabinDataInfo>.ValueCollection.Enumerator enumerator = SingletonBase<PlayerAirship>.Instance.CabinList.Values.GetEnumerator())
			{
				CabinDataInfo cabinDataInfo = null;
				Dictionary<BonusType, int[]> dictionary = null;
				while (enumerator.MoveNext())
				{
					cabinDataInfo = enumerator.Current;
					cabinDataInfo.ProduceLineCount = 1;
					Dictionary<int, Dictionary<BonusType, int[]>> afterModValues = cabinDataInfo.GetAfterModValues();
					foreach (Dictionary<BonusType, int[]> value in afterModValues.Values)
					{
						foreach (BonusType key5 in value.Keys)
						{
							if (key5 == (BonusType)0)
							{
								continue;
							}
							int num = CabinFormulaSelector.GetFinalModFormula((int)key5)?.Invoke(value[key5]) ?? 0;
							int num2 = cabinDataInfo.Row.AdditionLimitLookUp[(int)key5];
							if (num > num2)
							{
								num = num2;
							}
							switch (key5)
							{
							case BonusType.Exploration:
								if (num != 0)
								{
									value[key5][2] = num;
								}
								_allExplorationSkillList.Add(value[key5]);
								continue;
							case BonusType.BattleExp:
							case BonusType.Sepit:
								if (_allBattleSkillList.ContainsKey(value[key5][0]))
								{
									Dictionary<int, int> allBattleSkillList;
									Dictionary<int, int> dictionary2 = (allBattleSkillList = _allBattleSkillList);
									int key;
									int key2 = (key = value[key5][0]);
									key = allBattleSkillList[key];
									dictionary2[key2] = key + num;
								}
								else
								{
									_allBattleSkillList.Add(value[key5][0], num);
								}
								break;
							}
							if (key5 == BonusType.Production)
							{
								cabinDataInfo.ProduceLineCount += num;
							}
							if (_allBonusList.ContainsKey(key5))
							{
								Dictionary<BonusType, int> allBonusList;
								Dictionary<BonusType, int> dictionary3 = (allBonusList = _allBonusList);
								BonusType key3;
								BonusType key4 = (key3 = key5);
								int key = allBonusList[key3];
								dictionary3[key4] = key + num;
							}
							else
							{
								_allBonusList.Add(key5, num);
							}
						}
					}
				}
			}
		}

		public List<int[]> GetAllExplorationSkillList()
		{
			return _allExplorationSkillList;
		}

		public Dictionary<BonusType, int> GetAllBonusList()
		{
			return _allBonusList;
		}

		public Dictionary<int, int> GetAllBattleSkillList()
		{
			return _allBattleSkillList;
		}

		public Dictionary<BonusType, int[]> GetExplorationSkillList()
		{
			return _explorationSkillList;
		}

		public Dictionary<BonusType, int> GetBonusList()
		{
			return _bonusList;
		}
	}
}
