using Game.Core.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelOpeningMovie : PanelBase
	{
		[SerializeField]
		private GameObject _openingBgMask;

		protected override void OnPanelAwake()
		{
			SetOpeningBgMaskActive(isActive: false);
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

		public void SetOpeningBgMaskActive(bool isActive)
		{
			if ((bool)_openingBgMask)
			{
				_openingBgMask.SetGoActive(isActive);
			}
		}
	}
}
