using System;
using Game.Res.Common;

namespace Game.Res.Fx
{
	public sealed class FxHardpointCtrl : HardpointCtrlBase
	{
		public new FxHardpointConf Conf => base.Conf as FxHardpointConf;

		protected override Type GetRequiredConfType()
		{
			return typeof(FxHardpointConf);
		}
	}
}
