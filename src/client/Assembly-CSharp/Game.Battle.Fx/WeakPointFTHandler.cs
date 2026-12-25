using Game.Gui.Component.Common.FloatingText;

namespace Game.Battle.Fx
{
	public class WeakPointFTHandler : FxHandlerBase
	{
		public WeakPointFTHandler(bool isAutoIncreaseOrder)
			: base(isAutoIncreaseOrder)
		{
		}

		protected override bool OnCondition(DamageArgs args)
		{
			return args.IsWeakPoint;
		}

		protected override FxSet OnGetFxSet(DamageArgs args)
		{
			FTData fTData = new FTData();
			fTData.id = 9;
			fTData.spacingTimeRatio = parserData.Order;
			fTData.target = args.Defender.Doll.BottomHP;
			return new FxSet(fTData);
		}
	}
}
