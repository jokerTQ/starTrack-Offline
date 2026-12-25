using System.Collections.Generic;
using Game.Player.Level;
using UnityEngine;

namespace Game.Gui.Component.Common.LvExp
{
	public class UILvExpData
	{
		protected Dictionary<int, int> LvTable { get; set; }

		public bool IsAutoLvUp { get; protected set; }

		public int Lv { get; protected set; }

		public int Exp { get; protected set; }

		public int MaxExp
		{
			get
			{
				if (LvTable.ContainsKey(Lv))
				{
					return LvTable[Lv];
				}
				return 0;
			}
		}

		public bool IsLvFull => Lv == MaxLv;

		public bool IsExpFull => Exp == MaxExp;

		public int MaxLv { get; protected set; }

		public UILvExpData()
		{
		}

		public UILvExpData(bool isAutoLvUp, Level level)
		{
			IsAutoLvUp = isAutoLvUp;
			Lv = level.Lv;
			Exp = level.Xp;
			MaxLv = level.LvMax;
			LvTable = level.GetXpCapLookup();
		}

		public int CalculateExp(int exp)
		{
			if (exp > GetToNextLvExp())
			{
				exp -= GetToNextLvExp();
				Exp = MaxExp;
			}
			else
			{
				Exp += exp;
				exp = 0;
			}
			return exp;
		}

		public UILvState CalculateUpLv(int exp)
		{
			UILvState result = UILvState.None;
			while (exp > 0)
			{
				if (IsLvFull && IsExpFull)
				{
					exp = 0;
					break;
				}
				exp = CalculateExp(exp);
				if (IsExpFull && !IsLvFull)
				{
					if (!IsAutoLvUp)
					{
						result = UILvState.ExpFull;
						exp = 0;
						break;
					}
					LevelUp();
					result = UILvState.LvUp;
				}
			}
			return result;
		}

		public void LevelUp()
		{
			if (IsExpFull && !IsLvFull)
			{
				Lv++;
				Exp = 0;
			}
		}

		private int GetToNextLvExp()
		{
			return Mathf.Max(MaxExp - Exp, 0);
		}
	}
}
