using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Role;
using Game.Gui.Component.Role.Rule;
using Game.Item;
using Game.Player.Camping;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Giving
{
	public class UIGivingMenu : PanelBase
	{
		[SerializeField]
		private UIButton _btnGive;

		[SerializeField]
		private UIRoleTeamMenu _roleTeamMenu;

		[SerializeField]
		private UIGivingRoleInfo _roleInfo;

		[SerializeField]
		private UIGivingPresentList _presentList;

		[SerializeField]
		private UIGivingResult _result;

		private readonly int _SYU_JIN_KOU_ROLE_GROUP = 201;

		private bool _teamMenuInitDone;

		private bool _isSendingRpc;

		private TeamMenuRule _teamMenuRule = new GivingTeamMenuRule();

		private TeamBarRule _teamBarRule = new GivingTeamBarRule();

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			Init();
			AddEvent();
		}

		protected override void OnPanelDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				RemoveEvent();
			}
		}

		protected override void OnPanelDestroy()
		{
		}

		public void ShowRelationResult(string roleUID, int oriRelationValue)
		{
			_result.gameObject.SetGoActive(bActive: true);
			_result.Show(roleUID, oriRelationValue);
		}

		private void GivingResultReceived(CampingEvent evt)
		{
			_isSendingRpc = false;
			CloseLoadingMinor();
			_presentList.UpdateContent();
			CheckGiveButton();
		}

		private void CampingRpcError(CampingEvent evt)
		{
			_isSendingRpc = false;
			CloseLoadingMinor();
			_presentList.UpdateContent();
			CheckGiveButton();
		}

		private void ButtonGiveOnClick(GameObject go)
		{
			if (!_isSendingRpc)
			{
				if (_roleTeamMenu.CurrentRole == null)
				{
					Log.Warn("Role has not been selected yet");
					return;
				}
				if (_presentList.SelectedItem == null)
				{
					Log.Warn("Item has not been selected yet");
					return;
				}
				_isSendingRpc = true;
				OpenLoadingMinor();
				SingletonBase<PlayerCamping>.Instance.RequestServerCampingGift(_roleTeamMenu.CurrentRole.uid, _presentList.SelectedItem.Id);
			}
		}

		private void RoleOnClickAction(UIRoleTeamMenuEvent evt)
		{
			_roleInfo.SetRole(_roleTeamMenu.CurrentRole);
			CheckGiveButton();
		}

		private void PresentItemOnClickAction(ItemStruct item)
		{
			CheckGiveButton();
		}

		private void ResultNextOnClickAction()
		{
			_result.gameObject.SetGoActive(bActive: false);
		}

		private void Init()
		{
			_isSendingRpc = false;
			_btnGive.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonGiveOnClick;
			if (!_teamMenuInitDone)
			{
				_roleTeamMenu.SetRule(_teamMenuRule, _teamBarRule);
				_teamMenuInitDone = true;
			}
			_roleInfo.SetRole(_roleTeamMenu.CurrentRole);
			_presentList.Reset();
			_presentList.SetPresentItemOnClickAction(PresentItemOnClickAction);
			_result.SetButtonNextOnClickAction(ResultNextOnClickAction);
			_result.gameObject.SetGoActive(bActive: false);
			CheckGiveButton();
		}

		private void CheckGiveButton()
		{
			_btnGive.isEnabled = _roleTeamMenu.CurrentRole != null && _roleTeamMenu.CurrentRole.RoleGroup != _SYU_JIN_KOU_ROLE_GROUP && _presentList.SelectedItem != null;
		}

		private void AddEvent()
		{
			SingletonBase<PlayerCamping>.Instance.Event.AddNotExistListener(8, GivingResultReceived);
			SingletonBase<PlayerCamping>.Instance.Event.AddNotExistListener(2, CampingRpcError);
			_roleTeamMenu.Event.AddNotExistListener(3, RoleOnClickAction);
		}

		private void RemoveEvent()
		{
			SingletonBase<PlayerCamping>.Instance.Event.RemoveExistListener(8, GivingResultReceived);
			SingletonBase<PlayerCamping>.Instance.Event.RemoveExistListener(2, CampingRpcError);
			_roleTeamMenu.Event.RemoveExistListener(3, RoleOnClickAction);
		}

		private void OpenLoadingMinor()
		{
		}

		private void CloseLoadingMinor()
		{
		}

		private List<RoleData> GetTeamMember()
		{
			List<RoleData> list = new List<RoleData>();
			List<RoleData>[] teamRoles = SingletonBase<PlayerRole>.Instance.GetTeamRoles();
			for (int i = 0; i < teamRoles.Length; i++)
			{
				for (int j = 0; j < teamRoles[i].Count; j++)
				{
					list.Add(teamRoles[i][j]);
				}
			}
			return list;
		}

		private RoleData GetFirstTeamMember()
		{
			List<RoleData> teamMember = GetTeamMember();
			return (teamMember.Count <= 1) ? null : teamMember[0];
		}
	}
}
