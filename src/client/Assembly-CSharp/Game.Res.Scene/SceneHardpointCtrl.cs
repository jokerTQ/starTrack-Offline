using System;
using Game.Res.Common;

namespace Game.Res.Scene
{
	public sealed class SceneHardpointCtrl : HardpointCtrlBase
	{
		public new SceneHardpointConf Conf => base.Conf as SceneHardpointConf;

		protected override Type GetRequiredConfType()
		{
			return typeof(SceneHardpointConf);
		}
	}
}
