using System;
using Game.Res.Common;

namespace Game.Res.Character
{
	public sealed class CharHardpointCtrl : HardpointCtrlBase
	{
		public new CharHardpointConf Conf => base.Conf as CharHardpointConf;

		public Hardpoint HpBoneRoot => Conf.GetHp(Conf.HpBoneRootName);

		public Hardpoint HpCameraFocus => Conf.GetHp(Conf.HpCameraFocusName);

		public Hardpoint HpTop => Conf.GetHp(Conf.HpTopName);

		protected override Type GetRequiredConfType()
		{
			return typeof(CharHardpointConf);
		}
	}
}
