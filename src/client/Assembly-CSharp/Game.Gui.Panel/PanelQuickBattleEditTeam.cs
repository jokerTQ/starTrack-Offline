using System;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelQuickBattleEditTeam : PanelBase
	{
		[SerializeField]
		private UIPlayTween _ptEditTeamEnter;

		public EditTeam editTeam;

		[SerializeField]
		private UIPlayTween _backTween;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			_ptEditTeamEnter.Play(forward: true);
			Init();
			AddEvents();
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		public void EditTeamLeavePlayTweenOnFinished()
		{
			BR.GCorePanelMgr.RemovePanel("panel_quickbattle_editteam");
		}

		private void EditTeamCloseOnClick()
		{
			if (editTeam.CheckIsChanged())
			{
				BR.GPanelMgr.PushReturnEvent(EditTeamCloseOnClick);
				BR.GSceneMgr.ShowConfirmCacelMsg(1023, (Action<UnitSettingOption[]>)SendTeamCompileRpcAndLeave, (Action<UnitSettingOption[]>)LeaveEditTeam, (UnitSettingOption[])null);
			}
			else
			{
				_backTween.Play(forward: true);
			}
		}

		private void EditTeamReceived(RoleEvent evt)
		{
			PanelQuickBattle component = BR.GCorePanelMgr.GetPanel("panel_quickbattle").GetComponent<PanelQuickBattle>();
			if ((bool)component)
			{
				component.battleInfo.TeamSelect = SingletonBase<PlayerRole>.Instance.TeamSelect;
				component.battleInfo.Refresh();
			}
		}

		private void Init()
		{
			BR.GPanelMgr.PushReturnEvent(EditTeamCloseOnClick);
		}

		private void AddEvents()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(4, EditTeamReceived);
		}

		private void RemoveEvents()
		{
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(4, EditTeamReceived);
		}

		private void SendTeamCompileRpcAndLeave(UnitSettingOption[] param)
		{
			editTeam.SendTeamCompileRpc(null);
			_backTween.Play(forward: true);
		}

		private void LeaveEditTeam(UnitSettingOption[] param)
		{
			_backTween.Play(forward: true);
		}
	}
}
