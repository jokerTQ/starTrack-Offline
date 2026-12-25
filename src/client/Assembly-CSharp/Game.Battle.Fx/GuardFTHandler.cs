using Game.Gui.Component.Common.FloatingText;

namespace Game.Battle.Fx
{
	public class GuardFTHandler : FxHandlerBase
	{
		public GuardFTHandler(bool isAutoIncreaseOrder)
			: base(isAutoIncreaseOrder)
		{
		}

		protected override bool OnCondition(DamageArgs args)
		{
			return args.IsGuard;
		}

		protected override FxSet OnGetFxSet(DamageArgs args)
		{
			FTData fTData = new FTData();
			fTData.id = 4;
			fTData.spacingTimeRatio = parserData.Order;
			fTData.target = args.Defender.Doll.BottomHP;
			return new FxSet(fTData);
		}
	}
}
