using System;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Player.Role;

namespace Game.Gui.Component.Role.Rule
{
	public class KizunaTeamMenuRule : TeamMenuRule
	{
		private Action _onServerSaveReceiveCb;

		public bool IsModify { get; set; }

		public Action SaveModify { get; set; }

		public Action SaveCancel { get; set; }

		public void SaveChange(RoleData role)
		{
			if (IsModify)
			{
				BR.GPanelMgr.RegPureNeedShow("Kizuna");
				SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(16, OnServerSaveReceive);
				SingletonBase<PlayerRole>.Instance.ModifyKizunaMember(role, role.KizunaMembers);
			}
		}

		public bool CheckIsModify(Action cb)
		{
			if (IsModify)
			{
				UnitSettingOption unitSettingOption = new UnitSettingOption("action", cb);
				BR.GSceneMgr.ShowConfirmCacelMsg(165, ModifyConfirm, ModifyCancel, unitSettingOption);
				return true;
			}
			return false;
		}

		public override void CheckShowMenu()
		{
			if (!CheckIsModify(base.ShowMenu))
			{
				ShowMenu();
			}
		}

		protected override void OnRoleSelect(RoleData role)
		{
			if (role.IsKizunaMember)
			{
				BR.GSceneMgr.ShowConfirmMsg(161, null);
			}
			else if (role.NonRegular)
			{
				BR.GSceneMgr.ShowConfirmMsg(1209, null);
			}
			else if (!CheckIsModify(DoSelectTrue))
			{
				DoSelectTrue();
			}
		}

		private void DoSelectTrue()
		{
			SelectResult(value: true);
		}

		protected override bool CheckIsFiltered(RoleData role)
		{
			return role.IsInTeam(isReal: true) || role.IsKizunaMember || role.NonRegular;
		}

		private void ModifyConfirm(UnitSettingOption[] option)
		{
			Action onServerSaveReceiveCb = (Action)UnitSettingOption.FindOption(option, "action").value;
			SaveModify.SafeInvoke();
			_onServerSaveReceiveCb = onServerSaveReceiveCb;
		}

		private void ModifyCancel(UnitSettingOption[] option)
		{
			Action action = (Action)UnitSettingOption.FindOption(option, "action").value;
			SaveCancel.SafeInvoke();
			action.SafeInvoke();
		}

		private void OnServerSaveReceive(RoleEvent e)
		{
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(16, OnServerSaveReceive);
			BR.GPanelMgr.UnRegPureNeedShow("Kizuna");
			if (((ServerKizunaEventArgs)e.EventArgs).Success)
			{
				BR.GSceneMgr.ShowConfirmMsg(166, null);
				_onServerSaveReceiveCb.SafeInvoke();
				_onServerSaveReceiveCb = null;
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(167, null);
			}
		}
	}
}
