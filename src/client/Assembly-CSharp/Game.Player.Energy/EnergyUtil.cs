using Game.Common;
using Game.Res.Atlas;
using TitanUtil;

namespace Game.Player.Energy
{
	public class EnergyUtil
	{
		private class EnergySprite
		{
			public const int Action = 98;

			public const int Arena = 89;

			public const int EventAP = 90;
		}

		public static string GetEnergyName(EnergyType type)
		{
			switch (type)
			{
			case EnergyType.Action:
				return CommonUtil.GetText(996);
			case EnergyType.Arena:
				return CommonUtil.GetText(997);
			case EnergyType.EventAP:
				return CommonUtil.GetText(998);
			default:
				Log.Warn("Invalid energy type {0}", type);
				return string.Empty;
			}
		}

		public static int GetEnergySpriteID(EnergyType type)
		{
			switch (type)
			{
			case EnergyType.Action:
				return 98;
			case EnergyType.Arena:
				return 89;
			case EnergyType.EventAP:
				return 90;
			default:
				Log.Warn("Invalid energy type {0}", type);
				return 0;
			}
		}

		public static void SetCurrencySprite(EnergyType type, UISprite uiSprite, LoadAtlasOptions loadAtlasOptions = LoadAtlasOptions.None, int maxHeight = -1)
		{
			int energySpriteID = GetEnergySpriteID(type);
			if (energySpriteID == 0)
			{
				Log.Warn("Invalid energy type {0} to set currency sprite", type);
			}
			else
			{
				AtlasUtil.LoadAtlas(energySpriteID, uiSprite, loadAtlasOptions, null, maxHeight);
			}
		}
	}
}
