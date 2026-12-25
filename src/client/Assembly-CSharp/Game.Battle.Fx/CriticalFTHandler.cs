using Game.Gui.Component.Common.FloatingText;

namespace Game.Battle.Fx
{
	public class CriticalFTHandler : FxHandlerBase
	{
		public CriticalFTHandler(bool isAutoIncreaseOrder)
			: base(isAutoIncreaseOrder)
		{
		}

		protected override bool OnCondition(DamageArgs args)
		{
			return args.IsCritical;
		}

		protected override FxSet OnGetFxSet(DamageArgs args)
		{
			FTData fTData = new FTData();
			fTData.id = 3;
			fTData.spacingTimeRatio = parserData.Order;
			fTData.target = args.Defender.Doll.BottomHP;
			return new FxSet(fTData);
		}
	}
}
