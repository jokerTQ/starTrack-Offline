using System.Collections.Generic;
using Game.AirshipSimulation.Bonus;
using Game.Core.Common.Json;
using Game.Design;
using Newtonsoft.Json;
using TitanUtil;
using UnityEngine;

namespace Game.AirshipSimulation
{
	[JsonObject(MemberSerialization.OptIn)]
	public class CabinDataInfo
	{
		protected CabinType type;

		private Dictionary<int, Dictionary<BonusType, int[]>> _bonusResult;

		private float _cabinCloseTiming;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("tech_list")]
		public Dictionary<int, bool> UnLockTechList;

		[JsonProperty("crew_list")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<string, bool> CrewList;

		[JsonProperty("produce_menu")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, bool> ProduceMenu;

		[JsonProperty("produce_line")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, List<int>> ProduceLine;

		[JsonProperty("backing_line")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, List<int>> BackingLine;

		[JsonProperty("level")]
		public int CabinLevel;

		[JsonProperty("produce_line_count")]
		public int ProduceLineCount;

		[JsonProperty("remaining_time_sec")]
		public int remainingTimeSec;

		[JsonProperty("cabin_id")]
		public int CabinID;

		[JsonProperty("slot_id")]
		public int SlotID;

		[JsonProperty("origin_id")]
		public int OriginID;

		public GameObject Model;

		public R_DesignCabinRow Row
		{
			get
			{
				if (!RTDesignUtil.CabinForm.HasRow(CabinID))
				{
					Log.Warn("Init cabin fail the cabin id {0} no exist in RTDesignUtil.CabinForm", CabinID);
				}
				return RTDesignUtil.CabinForm.GetRow(CabinID);
			}
		}

		public R_DesignCabinRow GetOriginIDRow()
		{
			if (RTDesignUtil.CabinForm.HasRow(OriginID))
			{
				return RTDesignUtil.CabinForm.GetRow(OriginID);
			}
			Log.Warn("GetOriginIDRow fail, OriginID {0} no exist in RTDesignUtil.CabinForm", OriginID);
			return Row;
		}

		private void CalculateBonus()
		{
			Dictionary<int, CabinAdditionDataValue> additionValueMap = Row.AdditionValueMap;
			for (int i = 0; i < additionValueMap.Count; i++)
			{
				int[] array = new int[3];
				CabinAdditionDataValue additionValueGroup = GetAdditionValueGroup(i);
				for (int j = 0; j < array.Length; j++)
				{
					float num = 0f;
					num = additionValueGroup.Values[j];
					num += CalculateTechBonus(j, additionValueGroup);
					num += CalculateCrewBonus(j, additionValueGroup);
					array[j] = (int)num;
				}
				Dictionary<BonusType, int[]> dictionary = new Dictionary<BonusType, int[]>(BonusTypeComparer.CommInst);
				dictionary.Add((BonusType)additionValueMap[i].AdditionType, array);
				_bonusResult.Add(i, dictionary);
			}
		}

		private float CalculateTechBonus(int valueIndex, CabinAdditionDataValue dataValue)
		{
			CabinBonusRequest cabinBonusRequest = new CabinBonusRequest();
			cabinBonusRequest.DataInfo = this;
			cabinBonusRequest.DataValue = dataValue;
			cabinBonusRequest.ValueIndex = valueIndex;
			CabinTechBonusCalculator cabinTechBonusCalculator = new CabinTechBonusCalculator();
			return cabinTechBonusCalculator.Calculate(cabinBonusRequest);
		}

		private float CalculateCrewBonus(int valueIndex, CabinAdditionDataValue dataValue)
		{
			CabinBonusRequest cabinBonusRequest = new CabinBonusRequest();
			cabinBonusRequest.DataInfo = this;
			cabinBonusRequest.DataValue = dataValue;
			cabinBonusRequest.ValueIndex = valueIndex;
			CabinCrewBonusCalculator cabinCrewBonusCalculator = new CabinCrewBonusCalculator();
			return cabinCrewBonusCalculator.Calculate(cabinBonusRequest);
		}

		public bool HavingCrew()
		{
			return CrewList.Count > 0;
		}

		public bool HavingCrew(string crewID)
		{
			return CrewList.ContainsKey(crewID);
		}

		public string[] GetCrewUIDs()
		{
			string[] array = new string[CrewList.Count];
			CrewList.Keys.CopyTo(array, 0);
			return array;
		}

		public void GetProduct()
		{
		}

		private CabinAdditionDataValue GetAdditionValueGroup(int groupIndex)
		{
			return Row.AdditionValueMap[groupIndex];
		}

		public Dictionary<int, Dictionary<BonusType, int[]>> GetAfterModValues()
		{
			_bonusResult = new Dictionary<int, Dictionary<BonusType, int[]>>();
			CalculateBonus();
			return _bonusResult;
		}

		public void RoomInfo()
		{
		}

		public void SetCloseTiming()
		{
			_cabinCloseTiming = Time.realtimeSinceStartup + (float)remainingTimeSec;
		}

		public void SetNoti()
		{
			using (Dictionary<int, List<int>>.Enumerator enumerator = ProduceLine.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int key = enumerator.Current.Key;
					List<int> value = enumerator.Current.Value;
					if (value.Count >= 1)
					{
						int recipeRowID = value[0];
						int leftTimeSec = value[2];
						BR.GNoti.SendProduceFinish(key, recipeRowID, leftTimeSec);
					}
				}
			}
		}

		public int GetRemainingTimeSec()
		{
			float num = _cabinCloseTiming - Time.realtimeSinceStartup;
			if (num < 0f)
			{
				num = 0f;
			}
			return (int)num;
		}

		public bool IsCabinLife()
		{
			if (GetOriginIDRow().AddTimeMin == 0)
			{
				return true;
			}
			int num = GetRemainingTimeSec();
			return num > 0;
		}
	}
}
