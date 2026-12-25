using Defines;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component;
using Game.Player.General;
using Game.Player.Mail;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelOption : PanelBase
	{
		private const string CUSTOMER_SERVICE_NAME = "CustomerService";

		[SerializeField]
		private UIToggle _toggle;

		[SerializeField]
		private UIAudioMutedCtrl _btnMuted;

		[SerializeField]
		private GameObject _goUnreadMailNotofication;

		[SerializeField]
		private GameObject _customerServiceBtn;

		[SerializeField]
		private UIGrid _grid;

		private EventDispatcher<PanelOptionEvent> _event;

		public EventDispatcher<PanelOptionEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelOptionEvent>();
				}
				return _event;
			}
		}

		protected override void OnPanelAwake()
		{
			UIEventListener.Get(_customerServiceBtn).onClick = AskCustomerService;
		}

		protected override void OnPanelStart()
		{
			CheckCustomerServiceBtnActive();
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			MailChanged(null);
			SingletonBase<PlayerMail>.Instance.Event.AddNotExistListener(7, MailChanged);
			SingletonBase<PlayerMail>.Instance.Event.AddNotExistListener(2, MailChanged);
		}

		protected override void OnPanelDisable()
		{
			SingletonBase<PlayerMail>.Instance.Event.RemoveExistListener(7, MailChanged);
			SingletonBase<PlayerMail>.Instance.Event.RemoveExistListener(2, MailChanged);
		}

		protected override void OnPanelDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void GameSettingOnClick(GameObject go)
		{
		}

		private void MailChanged(MailEvent evt)
		{
			_goUnreadMailNotofication.SetGoActive(SingletonBase<PlayerMail>.Instance.UnreadMailCount > 0);
		}

		private void CheckCustomerServiceBtnActive()
		{
			bool bActive = RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("CustomerService");
			_customerServiceBtn.SetGoActive(bActive);
			_grid.Reposition();
		}

		private void AskCustomerService(GameObject go)
		{
			SingletonBase<PlayerGeneral>.Instance.AskCustomerService();
		}

		public void ReplyCustomerService(bool isEnable)
		{
			if (isEnable)
			{
				OnCustomerServiceClick();
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(250, null);
			}
		}

		private void OnCustomerServiceClick()
		{
			string arg = SingletonBase<PlayerGeneral>.Instance.Name;
			if (BR.Edition != E_Edition.ZHTW && BR.Edition == E_Edition.JAPAN)
			{
				Application.OpenURL($"https://akatukim.ujj.co.jp/faq/getsupport.html?player={arg}");
			}
		}
	}
}
