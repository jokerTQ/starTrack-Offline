using Defines;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelDisband : PanelBase
	{
		[SerializeField]
		private EditDisband _editDisband;

		private FProcOfVoid _closePanelCB;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			ShowPanel();
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		public void ShowPanel(FProcOfVoid returnEvent = null)
		{
			_closePanelCB = returnEvent;
			BR.GPanelMgr.PushReturnEvent(ClosePanel);
			_editDisband.gameObject.SetGoActive(bActive: true);
			_editDisband.ResetUI();
		}

		public void ClosePanel()
		{
			_editDisband.gameObject.SetGoActive(bActive: false);
			if (_closePanelCB != null)
			{
				_closePanelCB();
			}
		}
	}
}
