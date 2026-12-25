using System;
using Game.Res.Common;

namespace Game.Res.Character
{
	public sealed class CharMaterialCtrl : MaterialCtrlBase
	{
		public new CharMaterialConf Conf => (CharMaterialConf)base.Conf;

		protected override Type GetRequiredConfType()
		{
			return typeof(CharMaterialConf);
		}
	}
}
