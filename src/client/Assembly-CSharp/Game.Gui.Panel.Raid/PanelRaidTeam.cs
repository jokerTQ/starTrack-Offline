using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component;
using Game.Gui.Component.Colosseum;
using Game.Gui.Component.PanelFormation;
using Game.Gui.Event;
using Game.Player.General;
using Game.Player.Raid;
using Game.Player.Role;
using Game.Raid;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel.Raid
{
	public class PanelRaidTeam : PanelBase
	{
		[SerializeField]
		[Header("Main Team")]
		private FormationRoleHalf[] _teamMember;

		[SerializeField]
		private UIButton _attackerBtn;

		[SerializeField]
		private UIButton _magicianBtn;

		[SerializeField]
		private UIButton _defenderBtn;

		[SerializeField]
		private UIButton _leaderBtn;

		[SerializeField]
		private UIButton _saveBtn;

		[SerializeField]
		[Header("Char Selection")]
		private UIColosseumCrew _uiCrew;

		[SerializeField]
		private TweenPosition _crewTweenIn;

		private ProfessionType _professionType = ProfessionType.ATTACKER;

		private List<RoleData> _currentTeam = new List<RoleData>();

		public ProfessionType professionType
		{
			get
			{
				return _professionType;
			}
			set
			{
				_professionType = value;
			}
		}

		protected override void OnPanelAwake()
		{
			for (int i = 0; i < _teamMember.Length; i++)
			{
				UIMoveItem component = _teamMember[i].GetComponent<UIMoveItem>();
				if (component == null)
				{
					Log.Error("Button should also have UIMoveItem and FormationRoleIcon component");
				}
				component.Event.AddNotExistListener(MoveItemEvent.ITEM_ON_DROP, TeamToCrew);
			}
			_uiCrew.SetOnDropRolesAction(CrewToTeam);
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel, this);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			if (_attackerBtn == null)
			{
				Transform t = transform.Find("MainTeam/Button_Attacker");
				if (t != null) _attackerBtn = t.GetComponent<UIButton>();
			}
			if (_magicianBtn == null)
			{
				Transform t = transform.Find("MainTeam/Button_Magician");
				if (t != null) _magicianBtn = t.GetComponent<UIButton>();
			}
			if (_defenderBtn == null)
			{
				Transform t = transform.Find("MainTeam/Button_Defender");
				if (t != null) _defenderBtn = t.GetComponent<UIButton>();
			}
			if (_leaderBtn == null)
			{
				Transform t = transform.Find("MainTeam/Button_Leader");
				if (t != null) _leaderBtn = t.GetComponent<UIButton>();
			}
			InitPanel();
			if (SingletonBase<PlayerRaid>.Instance.teamSaved == null)
			{
				SingletonBase<PlayerRaid>.Instance.teamSaved = ClosePanel;
			}
			if (_attackerBtn != null) EventDelegate.Add(_attackerBtn.onClick, OnAttackerClick);
			if (_magicianBtn != null) EventDelegate.Add(_magicianBtn.onClick, OnMagicianClick);
			if (_defenderBtn != null) EventDelegate.Add(_defenderBtn.onClick, OnDefenderClick);
			if (_leaderBtn != null) EventDelegate.Add(_leaderBtn.onClick, OnLeaderClick);
			if (_saveBtn != null) EventDelegate.Add(_saveBtn.onClick, OnSaveClick);
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			SingletonBase<PlayerRaid>.Instance.teamSaved = null;
			if (_attackerBtn != null) EventDelegate.Remove(_attackerBtn.onClick, OnAttackerClick);
			if (_magicianBtn != null) EventDelegate.Remove(_magicianBtn.onClick, OnMagicianClick);
			if (_defenderBtn != null) EventDelegate.Remove(_defenderBtn.onClick, OnDefenderClick);
			if (_leaderBtn != null) EventDelegate.Remove(_leaderBtn.onClick, OnLeaderClick);
			if (_saveBtn != null) EventDelegate.Remove(_saveBtn.onClick, OnSaveClick);
		}

		protected override void OnPanelDestroy()
		{
		}

		public void OpenPanel()
		{
		}

		public void InitPanel()
		{
			SetNowTeam();
			UpdateTeamMember();
			_uiCrew.Init(_currentTeam);
		}

		public void ClosePanel()
		{
			BR.GCorePanelMgr.RemovePanel("panel_raid_team");
		}

		private void CrewToTeam(MoveItemEvent evt)
		{
			if (evt.dropSurface == null || evt.dropSurface.GetComponent<UIDragDropContainer>().reparentTarget == evt.source.transform.parent)
			{
				return;
			}
			FormationRoleIcon component = evt.source.GetComponent<FormationRoleIcon>();
			FormationRoleBase component2 = evt.dropSurface.GetComponent<FormationRoleBase>();
			if (component.Role == null)
			{
				return;
			}
			RoleData role = component.Role;
			int count = _currentTeam.Count;
			int num = Array.IndexOf(_teamMember, component2);
			if (ChkInsertInTeam(num, role))
			{
				if (num < count)
				{
					RoleData item = _currentTeam[num];
					_currentTeam.Remove(item);
					_currentTeam.Insert(num, role);
				}
				else
				{
					_currentTeam.Add(role);
				}
				UpdateAllData();
			}
		}

		private void TeamToCrew(MoveItemEvent evt)
		{
			FormationRoleBase formationRoleBase = ((!(evt.dropSurface == null)) ? evt.dropSurface.GetComponent<FormationRoleBase>() : null);
			FormationRoleBase component = evt.source.GetComponent<FormationRoleBase>();
			RoleData role = component.Role;
			int count = _currentTeam.Count;
			if (formationRoleBase == null)
			{
				if (count > 1)
				{
					_currentTeam.Remove(role);
					UpdateAllData();
				}
			}
			else if (formationRoleBase.Role != null)
			{
				int num = Array.IndexOf(_teamMember, component);
				if (evt.dropSurface.GetComponent<UIDragDropContainer>().reparentTarget == evt.source.transform.parent)
				{
					_currentTeam.Remove(role);
					_currentTeam.Insert(num, formationRoleBase.Role);
					num = Array.IndexOf(_teamMember, formationRoleBase);
					_currentTeam[num] = role;
				}
				else if (ChkInsertInTeam(num, formationRoleBase.Role))
				{
					_currentTeam.Remove(role);
					_currentTeam.Insert(num, formationRoleBase.Role);
				}
				else
				{
					_currentTeam.Remove(role);
				}
			}
		}

		private void UpdateTeamMember()
		{
			int count = _currentTeam.Count;
			for (int i = 0; i < _teamMember.Length; i++)
			{
				if (i >= count)
				{
					_teamMember[i].SetRole(null);
				}
				else
				{
					_teamMember[i].SetRole(_currentTeam[i]);
				}
			}
		}

		private void UpdateAllData()
		{
			UpdateTeamMember();
			_uiCrew.SettingCrew(_currentTeam);
		}

		private void SetNowTeam()
		{
			_currentTeam.Clear();
			PlayerRaid raid = SingletonBase<PlayerRaid>.Instance;
			string myName = SingletonBase<PlayerGeneral>.Instance != null ? SingletonBase<PlayerGeneral>.Instance.Name : "";
			MemberData self = null;
			if (raid.roomMemberDic != null && raid.roomMemberDic.memberDataDic != null)
			{
				foreach (KeyValuePair<string, MemberData> item in raid.roomMemberDic.memberDataDic)
				{
					if (item.Value != null && item.Value.name == myName)
					{
						self = item.Value;
						break;
					}
				}
			}
			if (self != null)
			{
				int job = self.job >= 1 && self.job <= 4 ? self.job : 1;
				_professionType = (ProfessionType)job;
				if (self.raidRoleDataDic != null)
				{
					AddSavedRole(self.raidRoleDataDic.TryGetValue(1, out RaidRoleData main) ? main : null);
					AddSavedRole(self.raidRoleDataDic.TryGetValue(2, out RaidRoleData support) ? support : null);
				}
				return;
			}
			string mainUid = PlayerPrefs.GetString("RaidTeamMainUid", "");
			string supportUid = PlayerPrefs.GetString("RaidTeamSupportUid", "");
			AddSavedRoleByUid(mainUid);
			AddSavedRoleByUid(supportUid);
		}

		private void AddSavedRole(RaidRoleData roleData)
		{
			if (roleData == null)
			{
				return;
			}
			RoleData role;
			if (SingletonBase<PlayerRole>.Instance.RolePool.TryGetValue(roleData.roleUid, out role))
			{
				AddTeamRole(role);
				return;
			}
			AddSavedRoleByUid(roleData.roleUid.ToString());
		}

		private void AddSavedRoleByUid(string uid)
		{
			if (string.IsNullOrEmpty(uid))
			{
				return;
			}
			foreach (RoleData value in SingletonBase<PlayerRole>.Instance.RolePool.Values)
			{
				if (value.uid == uid)
				{
					AddTeamRole(value);
					return;
				}
			}
		}

		private void AddTeamRole(RoleData role)
		{
			if (role == null || _currentTeam.Count >= 2)
			{
				return;
			}
			for (int i = 0; i < _currentTeam.Count; i++)
			{
				if (_currentTeam[i] != null && _currentTeam[i].RoleGroup == role.RoleGroup)
				{
					return;
				}
			}
			_currentTeam.Add(role);
		}

		private bool ChkInsertInTeam(int select, RoleData role)
		{
			for (int i = 0; i < _currentTeam.Count; i++)
			{
				if (_currentTeam[i] != null && _currentTeam[i].RoleGroup == role.RoleGroup)
				{
					if (i == select)
					{
						return true;
					}
					return false;
				}
			}
			return true;
		}

		private void playFadeIn()
		{
			_crewTweenIn.PlayForward();
		}

		private void playFadeOut()
		{
			_crewTweenIn.PlayReverse();
		}

		private void OnAttackerClick()
		{
			professionType = ProfessionType.ATTACKER;
		}

		private void OnMagicianClick()
		{
			professionType = ProfessionType.MAGICIAN;
		}

		private void OnDefenderClick()
		{
			professionType = ProfessionType.DEFENDER;
		}

		private void OnLeaderClick()
		{
			professionType = ProfessionType.LEADER;
		}

		private void OnSaveClick()
		{
			if (_currentTeam.Count < 2)
			{
				Debug.Log($"<color=#00ec00>MarkTest, this._currentTeam.Count = {_currentTeam.Count}, 數量小於2</color> ");
				return;
			}
			List<string> list = new List<string>();
			string uid = _currentTeam[0].uid;
			string uid2 = _currentTeam[1].uid;
			PlayerPrefs.SetString("RaidTeamMainUid", uid);
			PlayerPrefs.SetString("RaidTeamSupportUid", uid2);
			PlayerPrefs.SetInt("RaidTeamJob", (int)_professionType);
			SingletonBase<PlayerRaid>.Instance.RequestServerModifyTeam((int)_professionType, uid, uid2);
			Debug.Log($"<color=#00ec00>MarkTest, _professionType = {(int)_professionType}, main = {uid}, supprot = {uid2}</color> ");
		}
	}
}
