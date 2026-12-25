using System;
using Game.Res.Common;

namespace Game.Res.Camera
{
	public sealed class CameraHardpointCtrl : HardpointCtrlBase
	{
		public new CameraHardpointConf Conf => (CameraHardpointConf)base.Conf;

		protected override Type GetRequiredConfType()
		{
			return typeof(CameraHardpointConf);
		}
	}
}
