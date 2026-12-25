using System;
using Game.Res.Common;

namespace Game.Res.Item
{
	public sealed class ItemMaterialCtrl : MaterialCtrlBase
	{
		public new ItemMaterialConf Conf => (ItemMaterialConf)base.Conf;

		protected override Type GetRequiredConfType()
		{
			return typeof(ItemMaterialConf);
		}
	}
}
