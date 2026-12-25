using Game.Gui.Component.Common.FloatingText;

namespace Game.Battle.Fx
{
	public class ResistFTHandler : FxHandlerBase
	{
		public ResistFTHandler(bool isAutoIncreaseOrder)
			: base(isAutoIncreaseOrder)
		{
		}

		protected override bool OnCondition(DamageArgs args)
		{
			return args.IsResistant;
		}

		protected override FxSet OnGetFxSet(DamageArgs args)
		{
			FTData fTData = new FTData();
			fTData.id = 2;
			fTData.spacingTimeRatio = parserData.Order;
			fTData.target = args.Defender.Doll.BottomHP;
			return new FxSet(fTData);
		}
	}
}
