using System;
using Game.Design;
using Game.Player.Currency;

namespace Game.Currency
{
	public class SepithData
	{
		public int SepithEarth;

		public int SepithWater;

		public int SepithFire;

		public int SepithWind;

		public int SepithTime;

		public int SepithSpace;

		public int SepithMirage;

		public SepithData()
		{
			SepithEarth = 0;
			SepithWater = 0;
			SepithFire = 0;
			SepithWind = 0;
			SepithTime = 0;
			SepithSpace = 0;
			SepithMirage = 0;
		}

		public SepithData(R_DesignCostRow data)
		{
			if (data.IsAvailable())
			{
				for (int i = 0; i < 8; i++)
				{
					int currencyType = data.CurrType[i];
					int amount = data.CurrAmount[i];
					SetSepith(currencyType, amount);
				}
			}
		}

		public SepithData(SepithData data)
		{
			SepithEarth = data.SepithEarth;
			SepithWater = data.SepithWater;
			SepithFire = data.SepithFire;
			SepithWind = data.SepithWind;
			SepithTime = data.SepithTime;
			SepithSpace = data.SepithSpace;
			SepithMirage = data.SepithMirage;
		}

		public SepithData Clone()
		{
			return new SepithData(this);
		}

		public void AddSepithData(SepithData data, float multiple = 1f)
		{
			if (data != null)
			{
				SepithEarth += Convert.ToInt32((float)data.SepithEarth * multiple);
				SepithWater += Convert.ToInt32((float)data.SepithWater * multiple);
				SepithFire += Convert.ToInt32((float)data.SepithFire * multiple);
				SepithWind += Convert.ToInt32((float)data.SepithWind * multiple);
				SepithTime += Convert.ToInt32((float)data.SepithTime * multiple);
				SepithSpace += Convert.ToInt32((float)data.SepithSpace * multiple);
				SepithMirage += Convert.ToInt32((float)data.SepithMirage * multiple);
			}
		}

		public int GetSepith(int currencyType)
		{
			switch ((CurrencyType)currencyType)
			{
			case CurrencyType.SepithEarth:
				return SepithEarth;
			case CurrencyType.SepithWater:
				return SepithWater;
			case CurrencyType.SepithFire:
				return SepithFire;
			case CurrencyType.SepithWind:
				return SepithWind;
			case CurrencyType.SepithTime:
				return SepithTime;
			case CurrencyType.SepithSpace:
				return SepithSpace;
			case CurrencyType.SepithMirage:
				return SepithMirage;
			default:
				return 0;
			}
		}

		public void SetSepith(int currencyType, int amount)
		{
			switch ((CurrencyType)currencyType)
			{
			case CurrencyType.SepithEarth:
				SepithEarth = amount;
				break;
			case CurrencyType.SepithWater:
				SepithWater = amount;
				break;
			case CurrencyType.SepithFire:
				SepithFire = amount;
				break;
			case CurrencyType.SepithWind:
				SepithWind = amount;
				break;
			case CurrencyType.SepithTime:
				SepithTime = amount;
				break;
			case CurrencyType.SepithSpace:
				SepithSpace = amount;
				break;
			case CurrencyType.SepithMirage:
				SepithMirage = amount;
				break;
			}
		}
	}
}
