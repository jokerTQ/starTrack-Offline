using Game.Common;
using Game.Res.Atlas;
using TitanUtil;

namespace Game.Player.Currency
{
	public class CurrencyUtil
	{
		private class CurrencySprite
		{
			public const int Cash = 91;

			public const int Mira = 93;

			public const int SepithEarth = 191;

			public const int SepithWater = 192;

			public const int SepithFire = 193;

			public const int SepithWind = 194;

			public const int SepithTime = 195;

			public const int SepithSpace = 196;

			public const int SepithMirage = 197;

			public const int Friendship = 94;

			public const int GuildPoints = 86;

			public const int ColosseumPoints = 10110;
		}

		public static string GetCurrencyName(CurrencyType type)
		{
			switch (type)
			{
			case CurrencyType.Cash:
				return CommonUtil.GetText(1000);
			case CurrencyType.Mira:
				return CommonUtil.GetText(1001);
			case CurrencyType.SepithEarth:
				return CommonUtil.GetText(1002);
			case CurrencyType.SepithWater:
				return CommonUtil.GetText(1004);
			case CurrencyType.SepithFire:
				return CommonUtil.GetText(1003);
			case CurrencyType.SepithWind:
				return CommonUtil.GetText(1005);
			case CurrencyType.SepithTime:
				return CommonUtil.GetText(1006);
			case CurrencyType.SepithSpace:
				return CommonUtil.GetText(1007);
			case CurrencyType.SepithMirage:
				return CommonUtil.GetText(1008);
			case CurrencyType.Friendship:
				return CommonUtil.GetText(1009);
			case CurrencyType.GuildPoints:
				return CommonUtil.GetText(1381);
			case CurrencyType.ColosseumPoints:
				return CommonUtil.GetText(1384);
			default:
				Log.Warn("Invalid currency type {0}", type);
				return string.Empty;
			}
		}

		public static int GetCurrencySpriteID(CurrencyType type)
		{
			switch (type)
			{
			case CurrencyType.Cash:
				return 91;
			case CurrencyType.Mira:
				return 93;
			case CurrencyType.SepithEarth:
				return 191;
			case CurrencyType.SepithWater:
				return 192;
			case CurrencyType.SepithFire:
				return 193;
			case CurrencyType.SepithWind:
				return 194;
			case CurrencyType.SepithTime:
				return 195;
			case CurrencyType.SepithSpace:
				return 196;
			case CurrencyType.SepithMirage:
				return 197;
			case CurrencyType.Friendship:
				return 94;
			case CurrencyType.GuildPoints:
				return 86;
			case CurrencyType.ColosseumPoints:
				return 10110;
			default:
				Log.Warn("Invalid currency type {0}", type);
				return 0;
			}
		}

		public static void SetCurrencySprite(CurrencyType type, UISprite uiSprite, LoadAtlasOptions loadAtlasOptions = LoadAtlasOptions.None, int maxHeight = -1)
		{
			int currencySpriteID = GetCurrencySpriteID(type);
			if (currencySpriteID == 0)
			{
				Log.Warn("Invalid currency type {0} to set currency sprite", type);
			}
			else
			{
				AtlasUtil.LoadAtlas(currencySpriteID, uiSprite, loadAtlasOptions, null, maxHeight);
			}
		}
	}
}
