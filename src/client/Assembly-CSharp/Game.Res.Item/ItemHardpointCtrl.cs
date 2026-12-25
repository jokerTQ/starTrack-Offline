using System;
using Game.Res.Common;

namespace Game.Res.Item
{
	public sealed class ItemHardpointCtrl : HardpointCtrlBase
	{
		public new ItemHardpointConf Conf => base.Conf as ItemHardpointConf;

		protected override Type GetRequiredConfType()
		{
			return typeof(ItemHardpointConf);
		}
	}
}
