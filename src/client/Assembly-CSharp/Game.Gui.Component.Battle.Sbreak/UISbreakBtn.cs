using System;
using Game.Core.Extension;
using Game.Gui.Component.Common;

namespace Game.Gui.Component.Battle.Sbreak
{
	public class UISbreakBtn : UIClickBase
	{
		public bool IsEnabled => false;

		public Action<UISbreakBtn> OnClickCB { get; set; }

		protected override void OnDestroy()
		{
			OnClickCB = null;
			base.OnDestroy();
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			OnClickCB.SafeInvoke(this);
		}
	}
}
