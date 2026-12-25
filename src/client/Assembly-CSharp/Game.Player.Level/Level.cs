using System.Collections.Generic;
using System.Runtime.Serialization;
using Game.Design;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Level
{
	[JsonObject(MemberSerialization.OptIn)]
	public class Level
	{
		[JsonProperty("id")]
		protected int id;

		[JsonProperty("type")]
		protected LevelType type;

		[JsonProperty("uid")]
		protected string uid;

		[JsonProperty("lv")]
		protected int lv;

		[JsonProperty("xp")]
		protected int xp;

		protected R_DesignLevelRow Row => RTDesignUtil.LevelForm.GetRow(Id);

		public int Id => id;

		public LevelType Type => type;

		public string Uid => uid;

		public int Lv => lv;

		public int LvMin => Row.LvMin;

		public int LvMax => Row.LvMax;

		public int Xp => xp;

		public int XpCap => (Lv < LvMax) ? Row.GetXpCap(Lv) : 0;

		public int XpRequiredForLevelUp => Mathf.Max(XpCap - Xp, 0);

		[JsonConstructor]
		public Level()
		{
		}

		public Level(int id)
			: this(id, string.Empty)
		{
		}

		public Level(int id, string uid)
		{
			this.id = id;
			this.uid = uid;
			lv = Row.LvMin;
			xp = 0;
		}

		public Dictionary<int, int> GetXpCapLookup()
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int i = Row.LvMin; i <= Row.LvMax; i++)
			{
				dictionary[i] = ((i < Row.LvMax) ? Row.GetXpCap(i) : 0);
			}
			return dictionary;
		}

		public int CalcNewLv(int xp, out int newXp)
		{
			Dictionary<int, int> xpCapLookup = GetXpCapLookup();
			int num = Lv;
			newXp = Xp;
			do
			{
				int num2 = xpCapLookup[num] - newXp;
				if (num >= LvMax)
				{
					newXp = Mathf.Min(newXp + xp, num2);
					break;
				}
				if (xp >= num2)
				{
					if (Row.GetLvAutoUpdate(num))
					{
						num++;
						newXp = 0;
						xp -= num2;
					}
					else
					{
						newXp = num2;
						xp = 0;
					}
				}
				else
				{
					newXp += xp;
					xp = 0;
				}
			}
			while (xp > 0);
			return num;
		}

		public float CalculateIncreasePercent(int finalxp)
		{
			Dictionary<int, int> xpCapLookup = GetXpCapLookup();
			int num = xpCapLookup[Lv];
			return (float)(finalxp - Xp) / (float)num * 100f;
		}

		public LeveUpProcessData TestLvUp(int increasedXp)
		{
			Dictionary<int, int> xpCapLookup = GetXpCapLookup();
			LeveUpProcessData leveUpProcessData = new LeveUpProcessData();
			int num = Lv;
			int num2 = Xp;
			while (increasedXp > 0)
			{
				int num3 = xpCapLookup[num];
				int num4 = num3 - num2;
				float num5 = 0f;
				if (num >= LvMax)
				{
					num2 = Mathf.Min(num2 + increasedXp, num4);
					break;
				}
				if (increasedXp >= num4)
				{
					num5 = (float)num4 / (float)num3;
					leveUpProcessData.process.Add(num, num5);
					leveUpProcessData.totalIncreaseRate += num5;
					if (Row.GetLvAutoUpdate(num))
					{
						num++;
						num2 = 0;
						increasedXp -= num4;
					}
					else
					{
						num2 = num4;
						increasedXp = 0;
					}
				}
				else
				{
					num5 = (float)increasedXp / (float)num3;
					leveUpProcessData.process.Add(num, num5);
					leveUpProcessData.totalIncreaseRate += num5;
					num2 += increasedXp;
					increasedXp = 0;
				}
			}
			leveUpProcessData.finalLevel.id = id;
			leveUpProcessData.finalLevel.type = type;
			leveUpProcessData.finalLevel.uid = uid;
			leveUpProcessData.finalLevel.lv = num;
			leveUpProcessData.finalLevel.xp = num2;
			return leveUpProcessData;
		}

		public float GetNowProcess()
		{
			if (XpCap == 0)
			{
				return 1f;
			}
			return (float)Xp / (float)XpCap;
		}

		public bool IsLvXpMax()
		{
			if (Lv == LvMax && XpCap == 0)
			{
				return true;
			}
			return false;
		}

		[OnError]
		private void OnJsonError(StreamingContext context, ErrorContext errorContext)
		{
			Log.Error("{0}", errorContext.Error.ToString());
		}
	}
}
