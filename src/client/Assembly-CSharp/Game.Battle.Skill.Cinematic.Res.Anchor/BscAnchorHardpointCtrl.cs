using System;
using Game.Res.Common;

namespace Game.Battle.Skill.Cinematic.Res.Anchor
{
	public sealed class BscAnchorHardpointCtrl : HardpointCtrlBase
	{
		public new BscAnchorHardpointConf Conf => (BscAnchorHardpointConf)base.Conf;

		public Hardpoint HpRoot => Conf.GetHp(Conf.HpRootName);

		public Hardpoint HpAimpoint => Conf.GetHp(Conf.HpAimpointName);

		public Hardpoint HpChainCurrent => Conf.GetHp(Conf.HpChainCurrentName);

		public Hardpoint HpChainOrigin => Conf.GetHp(Conf.HpChainOriginName);

		protected override Type GetRequiredConfType()
		{
			return typeof(BscAnchorHardpointConf);
		}
	}
}
