using Game.Gui.Component.Battle.FloatingText;
using Game.Gui.Component.Common.FloatingText;
using UnityEngine;

namespace Game.Battle.Fx
{
	public class HPFTHandler : FxHandlerBase
	{
		public HPFTHandler(bool isAutoIncreaseOrder)
			: base(isAutoIncreaseOrder)
		{
		}

		protected override bool OnCondition(DamageArgs args)
		{
			return args.HasHP;
		}

		protected override FxSet OnGetFxSet(DamageArgs args)
		{
			FTData fTData = new FTData();
			fTData.id = 0;
			fTData.text = Mathf.Abs(args.HP).ToString();
			fTData.color = GetColor(args);
			fTData.spacingTimeRatio = parserData.Order;
			fTData.target = args.Defender.Doll.CameraHP;
			return new FxSet(fTData);
		}

		protected Color GetColor(DamageArgs args)
		{
			if (!args.IsDamage)
			{
				return (!args.IsCritical) ? UIFTColorConf.GainHP : UIFTColorConf.CriticalGainHP;
			}
			return (!args.IsCritical) ? UIFTColorConf.LostHP : UIFTColorConf.CriticalLostHP;
		}
	}
}
