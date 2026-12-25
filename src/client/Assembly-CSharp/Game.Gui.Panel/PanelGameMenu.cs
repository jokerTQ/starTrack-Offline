using System.Collections.Generic;
using Defines;
using Game.Core.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelGameMenu : PanelBase
	{
		[SerializeField]
		private UIButton _account;

		[SerializeField]
		private UIButton _language;

		[SerializeField]
		private UIButton _contract;

		[SerializeField]
		private UIButton _privacy;

		[SerializeField]
		private UIButton _system;

		[SerializeField]
		private UIButton _return;

		[SerializeField]
		private UIGrid _grid;

		protected override void OnPanelAwake()
		{
			if ((bool)_privacy)
			{
				_privacy.gameObject.SetGoActive(BR.Edition == E_Edition.JAPAN);
			}
			if ((bool)_grid)
			{
				UIWidget component = _grid.GetComponent<UIWidget>();
				if ((bool)component)
				{
					List<Transform> childList = _grid.GetChildList();
					_grid.cellHeight = (float)component.height / (float)childList.Count;
				}
				_grid.Reposition();
			}
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			if ((bool)_account)
			{
				EventDelegate.Add(_account.onClick, SwitchAccount);
			}
			if ((bool)_language)
			{
				EventDelegate.Add(_language.onClick, SwitchLanguage);
			}
			if ((bool)_contract)
			{
				EventDelegate.Add(_contract.onClick, OpenContract);
			}
			if ((bool)_privacy)
			{
				EventDelegate.Add(_privacy.onClick, OnPrivacyPage);
			}
			if ((bool)_system)
			{
				EventDelegate.Add(_system.onClick, OpenSystemMenu);
			}
			if ((bool)_return)
			{
				EventDelegate.Add(_return.onClick, ClosePanel);
			}
		}

		protected override void OnPanelDisable()
		{
			EventDelegate.Remove(_account.onClick, SwitchAccount);
			EventDelegate.Remove(_language.onClick, SwitchLanguage);
			EventDelegate.Remove(_contract.onClick, OpenContract);
			EventDelegate.Remove(_privacy.onClick, OnPrivacyPage);
			EventDelegate.Remove(_system.onClick, OpenSystemMenu);
			EventDelegate.Remove(_return.onClick, ClosePanel);
		}

		protected override void OnPanelDestroy()
		{
		}

		private void SwitchAccount()
		{
		}

		private void SwitchLanguage()
		{
		}

		private void OpenContract()
		{
		}

		private void OnPrivacyPage()
		{
			Application.OpenURL("https://akatukim.ujj.co.jp/faq/privacy.html");
		}

		private void OpenSystemMenu()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_game_setting", PanelAnchor.Center, PanelControlOption.ActivePanel, 910, PanelGroup.GameTopUI);
		}

		private void ClosePanel()
		{
			BR.GCorePanelMgr.ClosePanel("panel_game_menu");
		}
	}
}
