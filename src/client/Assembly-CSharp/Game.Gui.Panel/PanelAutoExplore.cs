using System;
using Game.AirshipSimulation;
using Game.Core.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelAutoExplore : PanelBase
	{
		private EventDelegate.Callback backBtnCallback;

		[SerializeField]
		private UITweener showTweener;

		[SerializeField]
		private UIButton backBtn;

		protected override void OnPanelAwake()
		{
			EventDelegate.Add(backBtn.onClick, CbOnClickBackBtn);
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

		public void Show()
		{
			showTweener.ResetToBeginning();
			showTweener.PlayForward();
		}

		public void SetCabinDataInfo(CabinDataInfo cabinDataInfo)
		{
		}

		public void AddOnClickBackBtnCB(EventDelegate.Callback callback)
		{
			backBtnCallback = (EventDelegate.Callback)Delegate.Combine(backBtnCallback, callback);
		}

		private void CbOnClickBackBtn()
		{
			if (backBtnCallback != null)
			{
				backBtnCallback();
				backBtnCallback = null;
			}
		}
	}
}
