using Game.Gui.Component.Battle.FloatingText;
using Game.Gui.Component.Common.FloatingText;
using UnityEngine;

namespace Game.Battle.Fx
{
	public class CPFTHandler : FxHandlerBase
	{
		public CPFTHandler(bool isAutoIncreaseOrder)
			: base(isAutoIncreaseOrder)
		{
		}

		protected override bool OnCondition(DamageArgs args)
		{
			return args.HasCP;
		}

		protected override FxSet OnGetFxSet(DamageArgs args)
		{
			FTData fTData = new FTData();
			fTData.id = 0;
			fTData.text = Mathf.Abs(args.CP).ToString();
			fTData.color = GetColor(args);
			fTData.spacingTimeRatio = parserData.Order;
			fTData.target = args.Defender.Doll.CameraHP;
			return new FxSet(fTData);
		}

		protected Color GetColor(DamageArgs args)
		{
			if (!args.IsDamage)
			{
				return (!args.IsCritical) ? UIFTColorConf.GainCP : UIFTColorConf.CriticalGainCP;
			}
			return (!args.IsCritical) ? UIFTColorConf.LostCP : UIFTColorConf.CriticalLostCP;
		}
	}
}
