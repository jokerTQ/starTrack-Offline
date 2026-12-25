using System;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Player.Dungeon;
using Game.Player.Quest;
using UnityEngine;

namespace Game.Gui.Panel.Notifier.Updater
{
	public class BCUpdater : NotifyUpdater
	{
		public const long TEN_LOTTERTY_COST = 2250L;

		[SerializeField]
		private UIGrid _uiGrid;

		[SerializeField]
		private UILabel _bcNumber;

		[SerializeField]
		private UILabel _tipLabel;

		[SerializeField]
		private UILabel _bcLabel;

		[SerializeField]
		private GameObject _gachaBtn;

		[SerializeField]
		private GameObject _tipObject;

		[SerializeField]
		private GameObject _tipButton;

		private void Start()
		{
			EventDelegate.Add(_gachaBtn.GetComponent<UIButton>().onClick, OnGachaLinkClick);
		}

		public override void UpdateNotifier(object[] args)
		{
			if (args != null && args.Length >= 3 && _bcNumber != null)
			{
				_bcNumber.text = args[1].ToString();
				long num = (long)args[2];
				if (SingletonBase<PlayerDungeon>.Instance.IsInGame)
				{
					_tipButton.SetGoActive(bActive: false);
				}
				else if (num >= 2250)
				{
					_tipButton.SetGoActive(bActive: true);
					_tipLabel.text = CommonUtil.GetText(200001063);
					_tipObject.SetGoActive(bActive: false);
					_gachaBtn.SetGoActive(bActive: true);
				}
				else
				{
					_tipButton.SetGoActive(bActive: true);
					_tipLabel.text = CommonUtil.GetText(200001014);
					_bcLabel.text = string.Format(CommonUtil.GetText(200001017), num.ToString());
					_gachaBtn.SetGoActive(bActive: false);
					_tipObject.SetGoActive(bActive: true);
				}
				_uiGrid.repositionNow = true;
				_uiGrid.Reposition();
			}
		}

		private static void OnOnGachaLinkLaunchedPanelGachaDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelGacha panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelGacha>();
			if (!panel.GetLockButton)
			{
				panel.StartPanel();
			}
		}

		private void OnGachaLinkClick()
		{
			QuestStatus status = QuestUtil.GetStatus(9004);
			if (status != QuestStatus.Completed)
			{
				BR.GSceneMgr.ShowConfirmMsg(100020024, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerGacha"))
			{
				BR.GSceneMgr.ShowConfirmMsg(250, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else
			{
				BR.GCorePanelMgr.LaunchPanel("panel_gacha", PanelAnchor.Center, OnOnGachaLinkLaunchedPanelGachaDo, PanelControlOption.ActivePanel);
			}
		}
	}
}
