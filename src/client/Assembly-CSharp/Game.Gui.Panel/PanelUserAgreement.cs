using Game.Core.Gui.Panel;
using Game.Gui.Component.Common;
using Game.Scene;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelUserAgreement : PanelBase
	{
		private const string LOGIN_MASK_TAG = "LoginMaskTag";

		[SerializeField]
		private UIButton _agreeBtn;

		[SerializeField]
		private UIClickDelegate _buttonClickAgree;

		[SerializeField]
		private UIScrollView _agreeScrollView;

		[SerializeField]
		private UIDragScrollView _dragScrollView;

		[SerializeField]
		private UISlider _aggreeSlider;

		[SerializeField]
		private GameObject _warnningInfo;

		[SerializeField]
		private UIClickDelegate _buttonClickClose;

		[SerializeField]
		private UIClickDelegate _closeInfoBtn;

		public UIPanel uiPanel { get; private set; }

		public bool CanClickAgree => true;

		private void onUserClickAgree()
		{
			APKUserAgreeManager.SetArgeementStatus(status: true);
			PanelLogin panel = BR.GCorePanelMgr.GetPanel<PanelLogin>("panel_login");
			panel.ShowLoginEnableInfo();
			BR.GCorePanelMgr.ClosePanel("panel_useragreement");
		}

		private void onUserClickClose()
		{
			_dragScrollView.enabled = false;
			_warnningInfo.SetGoActive(bActive: true);
		}

		private void onUserClickInfo()
		{
			_dragScrollView.enabled = true;
			_warnningInfo.SetGoActive(bActive: false);
		}

		private void onBoardScroll()
		{
			_agreeBtn.isEnabled = CanClickAgree;
		}

		protected override void OnPanelAwake()
		{
			uiPanel = GetComponent<UIPanel>();
			_buttonClickAgree.DoLeftClick = onUserClickAgree;
			_warnningInfo.SetGoActive(bActive: false);
			_buttonClickClose.DoLeftClick = onUserClickClose;
			_closeInfoBtn.DoLeftClick = onUserClickInfo;
		}

		protected override void OnPanelStart()
		{
		}

		private void Update()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			if ((bool)_agreeScrollView)
			{
				if ((bool)_agreeScrollView.verticalScrollBar)
				{
					EventDelegate.Add(_agreeScrollView.verticalScrollBar.onChange, onBoardScroll);
				}
				if ((bool)_agreeScrollView.horizontalScrollBar)
				{
					EventDelegate.Add(_agreeScrollView.verticalScrollBar.onChange, onBoardScroll);
				}
			}
		}

		protected override void OnPanelDisable()
		{
			if ((bool)_agreeScrollView)
			{
				if ((bool)_agreeScrollView.verticalScrollBar)
				{
					EventDelegate.Remove(_agreeScrollView.verticalScrollBar.onChange, onBoardScroll);
				}
				if ((bool)_agreeScrollView.horizontalScrollBar)
				{
					EventDelegate.Remove(_agreeScrollView.verticalScrollBar.onChange, onBoardScroll);
				}
			}
		}

		protected override void OnPanelDestroy()
		{
		}
	}
}
