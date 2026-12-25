using Game.Core.Gui.Panel;

namespace Game.Gui.Panel
{
	public class CCommPanel : PanelBase
	{
		protected override void OnPanelAwake()
		{
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.AddNoPolicyRemove(base.name);
			}
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}
	}
}
