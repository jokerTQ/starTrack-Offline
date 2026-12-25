using System;
using Game.Res.Common;

namespace Game.Res.Exploration
{
	public sealed class AirshipHardpointCtrl : HardpointCtrlBase
	{
		protected override Type GetRequiredConfType()
		{
			return typeof(AirshipHardpointConf);
		}
	}
}
