using Game.Gui.Component.Common.FloatingText;

namespace Game.Battle.Fx
{
	public class MissFTHandler : FxHandlerBase
	{
		public MissFTHandler(bool isAutoIncreaseOrder)
			: base(isAutoIncreaseOrder)
		{
		}

		protected override bool OnCondition(DamageArgs args)
		{
			return !args.IsHit;
		}

		protected override FxSet OnGetFxSet(DamageArgs args)
		{
			FTData fTData = new FTData();
			fTData.id = 1;
			fTData.spacingTimeRatio = parserData.Order;
			fTData.target = args.Defender.Doll.BottomHP;
			return new FxSet(fTData);
		}
	}
}
