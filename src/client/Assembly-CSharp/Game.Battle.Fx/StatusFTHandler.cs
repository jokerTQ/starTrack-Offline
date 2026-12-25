using Game.Gui.Component.Common.FloatingText;

namespace Game.Battle.Fx
{
	public class StatusFTHandler : FxHandlerBase
	{
		public StatusFTHandler(bool isAutoIncreaseOrder)
			: base(isAutoIncreaseOrder)
		{
		}

		protected override bool OnCondition(DamageArgs args)
		{
			return args.status.Count > 0;
		}

		protected override FxSet OnGetFxSet(DamageArgs args)
		{
			FxSet fxSet = new FxSet();
			for (int i = 0; i < args.status.Count; i++)
			{
				if (args.status[i].Add && args.status[i].status.FxOnFloatingText != 0)
				{
					FTData fTData = new FTData();
					fTData.id = args.status[i].status.FxOnFloatingText;
					fTData.spacingTimeRatio = parserData.Order;
					fTData.target = args.Defender.Doll.BottomHP;
					fxSet.AddFTData(fTData);
					parserData.Order++;
				}
			}
			return fxSet;
		}
	}
}
