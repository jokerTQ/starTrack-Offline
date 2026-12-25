using Game.Core.Gui.Panel;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelConnecting : PanelBase
	{
		[SerializeField]
		private Animation _animation;

		protected override void OnPanelAwake()
		{
			if (_animation == null)
			{
				Log.Error("This animation is null");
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
