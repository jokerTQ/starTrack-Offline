using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Gui.Component.Role;
using Game.Gui.Component.Role.Rule;
using Game.Gui.Panel;
using Game.Player.Conquering;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Conquering
{
	public class UIConqueringEditTeam : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btnConfirm;

		[SerializeField]
		private UIPlayTween _ptTeamFadeIn;

		[SerializeField]
		private UIPlayTween _ptTeamFadeOut;

		[SerializeField]
		private UILabel _lbTeamScore;

		[SerializeField]
		private UILabel _lbTeamID;

		[SerializeField]
		private UILabel _lbCredit;

		[SerializeField]
		private UIRoleIconMenu _crewIconMenu;

		[SerializeField]
		private List<UIRoleIcon> _teamIconList;

		[SerializeField]
		private UIRoleIconMouseHandler _teamMouseHandler;

		[SerializeField]
		private UIConqueringEditTeamTab[] _teamTabs;

		[SerializeField]
		private UIConqueringRoleStatus _roleStatus;

		private int _teamID = 1;

		private bool _teamSwitching;

		private ConqueringRule _rule = new ConqueringRule();

		private RoleData _longPressRoleData;

		public int CurTeamID => _teamID;

		public Dictionary<int, List<RoleData>> SelectedRoles => _rule.TeamRoles;

		public Action<UIConqueringEditTeam> ConfirmOnClick { get; set; }

		public Action CloseOnClick { get; set; }

		private void Awake()
		{
			_btnConfirm.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonConfirmOnClick;
			for (int i = 0; i < _teamTabs.Length; i++)
			{
				_teamTabs[i].OnClickAction = TeamTabOnClick;
			}
		}

		private void OnEnable()
		{
			Reset();
			AddEvent();
			_teamSwitching = false;
			_roleStatus.SetRole(null);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				RemoveEvent();
			}
		}

		private void TeamEditted(ConqueringEvent evt)
		{
			UpdateInfo();
		}

		private void CrewRoleIconOnClick(UIRoleIconEvent evt)
		{
			_roleStatus.SetRole(evt.Icon.UIRole.Role);
		}

		private void CrewRoleIconOnDrop(UIRoleIconEvent evt)
		{
			CrewToTeam(evt);
		}

		private void CrewRoleLongPress(UIRoleIconEvent evt)
		{
			if (!(evt.Icon == null) && ConqueringUtil.IsTeamEdittable())
			{
				UIRoleIcon icon = evt.Icon;
				_longPressRoleData = icon.UIRole.Role;
				PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, SetCharInfo);
			}
		}

		private void SetCharInfo()
		{
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			panel.SetRole(_longPressRoleData, DisplayType.Conquering);
		}

		private void CrewRoleIconOnHoverEnter(UIRoleIconEvent evt)
		{
		}

		private void CrewRoleIconOnHoverExit(UIRoleIconEvent evt)
		{
		}

		private void TeamRoleIconOnClick(UIRoleIconEvent evt)
		{
			_roleStatus.SetRole(evt.Icon.UIRole.Role);
		}

		private void TeamRoleIconOnDrop(UIRoleIconEvent evt)
		{
			TeamToCrew(evt);
		}

		private void TeamRoleIconOnHoverEnter(UIRoleIconEvent evt)
		{
		}

		private void TeamRoleIconOnHoverExit(UIRoleIconEvent evt)
		{
		}

		private void ButtonConfirmOnClick(GameObject go)
		{
			if (ConfirmOnClick != null)
			{
				ConfirmOnClick(this);
			}
		}

		private void ButtonCancelOnClick(GameObject go)
		{
			if (!_teamSwitching && CloseOnClick != null)
			{
				CloseOnClick();
			}
		}

		private void TeamTabOnClick(int teamID)
		{
			if (!_teamSwitching && _teamID != teamID)
			{
				_teamSwitching = true;
				_teamID = teamID;
				ActivateTeamTabCollider(active: false);
				TeamFadeOut();
			}
		}

		private void TeamFadeIn()
		{
			EventDelegate.Add(_ptTeamFadeIn.onFinished, OnTeamFadeInFinishDo, oneShot: true);
			_ptTeamFadeIn.Play(forward: true);
		}

		private void OnTeamFadeInFinishDo()
		{
			_teamSwitching = false;
			ActivateTeamTabCollider(active: true);
		}

		private void TeamFadeOut()
		{
			EventDelegate.Add(_ptTeamFadeOut.onFinished, OnTeamFadeOutFinshDo, oneShot: true);
			_ptTeamFadeOut.Play(forward: true);
		}

		private void OnTeamFadeOutFinshDo()
		{
			SetRolesToTeamRoleIcon();
			UpdateInfo();
			TeamFadeIn();
		}

		private void CrewToTeam(UIRoleIconEvent evt)
		{
			if (evt.DropTarget == null || !ConqueringUtil.IsTeamEdittable())
			{
				return;
			}
			UIRoleIcon icon = evt.Icon;
			UIRoleIcon component = evt.DropTarget.GetComponent<UIRoleIcon>();
			if (component == null || component.UIRole == null)
			{
				return;
			}
			for (int i = 0; i < _crewIconMenu.UIRoleIcons.Count; i++)
			{
				if (component == _crewIconMenu.UIRoleIcons[i])
				{
					return;
				}
			}
			if (component.UIRole.Role == null)
			{
				AddRoleToTeam(component, icon);
			}
			else
			{
				SwapRoleFromTeamToCrew(component, icon.UIRole);
			}
			UpdateInfo();
		}

		private void TeamToCrew(UIRoleIconEvent evt)
		{
			if (!ConqueringUtil.IsTeamEdittable())
			{
				return;
			}
			UIRoleIcon uIRoleIcon = ((!(evt.DropTarget != null)) ? null : evt.DropTarget.GetComponent<UIRoleIcon>());
			UIRoleIcon icon = evt.Icon;
			if (uIRoleIcon != null)
			{
				bool flag = false;
				for (int i = 0; i < _teamIconList.Count; i++)
				{
					if (_teamIconList[i].UIRole == uIRoleIcon.UIRole)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					SwapRoleInTeam(icon, uIRoleIcon);
				}
				else
				{
					SwapRoleFromTeamToCrew(icon, uIRoleIcon.UIRole);
				}
			}
			else
			{
				RemoveRoleFromTeam(icon);
			}
			UpdateInfo();
		}

		private void AddRoleToTeam(UIRoleIcon teamRoleIcon, UIRoleIcon crewRoleIcon)
		{
			if (ConqueringUtil.IsTeamEdittable())
			{
				ConqueringRule.OperationStatus addToTeamStatus = _rule.GetAddToTeamStatus(crewRoleIcon.UIRole.Role);
				if (CheckStatusAndShowMessage(addToTeamStatus))
				{
					RemoveRoleFromOtherTeam(crewRoleIcon.UIRole.Role);
					teamRoleIcon.SetData(_rule.GetUIRoleDataForTeam(crewRoleIcon.UIRole.Role));
				}
			}
		}

		private void RemoveRoleFromOtherTeam(RoleData role)
		{
			IEnumerator<int> enumerator = _rule.TeamRoles.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == _teamID)
				{
					continue;
				}
				List<RoleData> list = _rule.TeamRoles[enumerator.Current];
				for (int num = list.Count - 1; num >= 0; num--)
				{
					if (list[num].RoleGroup == role.RoleGroup)
					{
						list.RemoveAt(num);
					}
				}
			}
		}

		private void RemoveRoleFromTeam(UIRoleIcon teamRoleIcon)
		{
			if (ConqueringUtil.IsTeamEdittable())
			{
				ConqueringRule.OperationStatus removeFromTeamStatus = _rule.GetRemoveFromTeamStatus(teamRoleIcon.UIRole.Role);
				if (CheckStatusAndShowMessage(removeFromTeamStatus))
				{
					teamRoleIcon.SetData(_rule.GetUIRoleDataForTeam(null));
				}
			}
		}

		private void SwapRoleInTeam(UIRoleIcon teamRoleIconA, UIRoleIcon teamRoleIconB)
		{
			UIRoleData uIRole = teamRoleIconA.UIRole;
			teamRoleIconA.SetData(teamRoleIconB.UIRole);
			teamRoleIconB.SetData(uIRole);
		}

		private void SwapRoleFromTeamToCrew(UIRoleIcon teamRoleIcon, UIRoleData crewRoleData)
		{
			if (ConqueringUtil.IsTeamEdittable())
			{
				ConqueringRule.OperationStatus swapRoleStatus = _rule.GetSwapRoleStatus(teamRoleIcon.UIRole.Role, crewRoleData.Role);
				if (CheckStatusAndShowMessage(swapRoleStatus))
				{
					RemoveRoleFromOtherTeam(crewRoleData.Role);
					teamRoleIcon.SetData(_rule.GetUIRoleDataForTeam(crewRoleData.Role));
				}
			}
		}

		private bool CheckStatusAndShowMessage(ConqueringRule.OperationStatus status)
		{
			switch (status)
			{
			case ConqueringRule.OperationStatus.NonRegular:
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(1205, null);
				break;
			case ConqueringRule.OperationStatus.IsKizunaMember:
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(1224, null);
				break;
			case ConqueringRule.OperationStatus.TeamSlotFull:
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(1153, null);
				break;
			}
			return status == ConqueringRule.OperationStatus.Pass;
		}

		private void Reset()
		{
			ResetTeamRoles();
			ResetCrewRoles();
			UpdateInfo();
		}

		private void ResetCrewRoles()
		{
			_crewIconMenu.UpdateRoleData(_rule, GetConqueringCrewRoles());
		}

		private void ResetTeamRoles()
		{
			Dictionary<int, List<RoleData>> dictionary = new Dictionary<int, List<RoleData>>();
			IEnumerator<int> enumerator = SingletonBase<PlayerConquering>.Instance.TeamData.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				List<string> curRoleUIDs = SingletonBase<PlayerConquering>.Instance.TeamData[enumerator.Current].curRoleUIDs;
				List<RoleData> list = new List<RoleData>();
				for (int i = 0; i < curRoleUIDs.Count; i++)
				{
					string text = curRoleUIDs[i];
					RoleData roleData = null;
					roleData = ((!SingletonBase<PlayerConquering>.Instance.RoleOriData.ContainsKey(text)) ? SingletonBase<PlayerRole>.Instance.GetRole(curRoleUIDs[i], showErrorMsg: false) : SingletonBase<PlayerConquering>.Instance.GetOriRoleData(text));
					if (roleData == null)
					{
						SingletonBase<PlayerConquering>.Instance.RoleHelperData.TryGetValue(curRoleUIDs[i], out roleData);
					}
					list.Add(roleData);
				}
				dictionary[enumerator.Current] = list;
			}
			_rule.TeamRoles = dictionary;
			SetRolesToTeamRoleIcon();
		}

		private void SetRolesToTeamRoleIcon()
		{
			List<RoleData> list = _rule.TeamRoles[_teamID];
			for (int i = 0; i < _teamIconList.Count; i++)
			{
				RoleData roledata = ((i >= list.Count) ? null : list[i]);
				UIRoleData uIRoleDataForTeam = _rule.GetUIRoleDataForTeam(roledata, i);
				_teamIconList[i].SetData(uIRoleDataForTeam);
			}
			_rule.CurTeamID = _teamID;
		}

		private void UpdateInfo()
		{
			UpdateTeamMerberOrder();
			UpdateTeamScoreLabel();
			UpdateTeamConfirmButton();
			UpdateTeamUIMoveItem();
			UpdateTeamID();
			UpdateTeamCredit();
			int page = _crewIconMenu.Page;
			_crewIconMenu.UpdateRoleData(_rule, GetConqueringCrewRoles());
			_crewIconMenu.SetPage(page);
		}

		private void UpdateTeamMerberOrder()
		{
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < _teamIconList.Count; i++)
			{
				if (_teamIconList[i].UIRole != null && _teamIconList[i].UIRole.Role != null)
				{
					list.Add(_teamIconList[i].UIRole.Role);
				}
			}
			for (int j = 0; j < _teamIconList.Count; j++)
			{
				RoleData roledata = ((j >= list.Count) ? null : list[j]);
				UIRoleData uIRoleDataForTeam = _rule.GetUIRoleDataForTeam(roledata, j);
				_teamIconList[j].SetData(uIRoleDataForTeam);
			}
			_rule.TeamRoles[_teamID] = list;
		}

		private void UpdateTeamScoreLabel()
		{
			if (!(_lbTeamScore == null))
			{
				List<RoleData> teamRoleDataList = GetTeamRoleDataList();
				int teamScore = RoleUtil.GetTeamScore(teamRoleDataList);
				_lbTeamScore.text = $"{teamScore}";
			}
		}

		private void UpdateTeamConfirmButton()
		{
			if (!(_btnConfirm == null))
			{
				_btnConfirm.isEnabled = IsTeamChanged() && ConqueringUtil.IsTeamEdittable();
			}
		}

		private void UpdateTeamUIMoveItem()
		{
			for (int i = 0; i < _teamIconList.Count; i++)
			{
				UIMoveItem component = _teamIconList[i].GetComponent<UIMoveItem>();
				component.enabled = ConqueringUtil.IsTeamEdittable() && _teamIconList[i].UIRole != null && _teamIconList[i].UIRole.Role != null;
			}
		}

		private void UpdateTeamID()
		{
			if (!(_lbTeamID == null))
			{
				_lbTeamID.text = $"{_teamID}";
			}
		}

		private void UpdateTeamCredit()
		{
			if (!(_lbCredit == null))
			{
				int credit = SingletonBase<PlayerConquering>.Instance.TeamData[_teamID].credit;
				_lbCredit.text = $"{credit}";
			}
		}

		private void ActivateTeamTabCollider(bool active)
		{
			for (int i = 0; i < _teamTabs.Length; i++)
			{
				_teamTabs[i].Btn.isEnabled = active;
			}
		}

		private List<RoleData> GetConqueringCrewRoles()
		{
			List<RoleData> list = new List<RoleData>();
			IEnumerator<KeyValuePair<int, RoleData>> enumerator = SingletonBase<PlayerRole>.Instance.RolePool.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.Rarity >= 4)
				{
					list.Add(enumerator.Current.Value);
				}
			}
			using (Dictionary<string, RoleData>.Enumerator enumerator2 = SingletonBase<PlayerConquering>.Instance.RoleHelperData.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					RoleData value = enumerator2.Current.Value;
					value.uid = enumerator2.Current.Key;
					if (value.Rarity >= 4)
					{
						list.Add(value);
					}
				}
				return list;
			}
		}

		private List<RoleData> GetTeamRoleDataList()
		{
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < _teamIconList.Count; i++)
			{
				if (_teamIconList[i].UIRole != null && _teamIconList[i].UIRole.Role != null)
				{
					list.Add(_teamIconList[i].UIRole.Role);
				}
			}
			return list;
		}

		private bool IsTeamChanged()
		{
			IEnumerator<int> enumerator = _rule.TeamRoles.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				int current = enumerator.Current;
				List<RoleData> list = _rule.TeamRoles[current];
				List<string> curRoleUIDs = SingletonBase<PlayerConquering>.Instance.TeamData[current].curRoleUIDs;
				if (list.Count != curRoleUIDs.Count)
				{
					return true;
				}
				for (int i = 0; i < list.Count; i++)
				{
					if (curRoleUIDs[i] != list[i].uid)
					{
						return true;
					}
				}
			}
			return false;
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("ConqueringEditTeam");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("ConqueringEditTeam");
		}

		private void AddEvent()
		{
			_crewIconMenu.Event.AddNotExistListener(3, CrewRoleIconOnClick);
			_crewIconMenu.Event.AddNotExistListener(4, CrewRoleIconOnDrop);
			_crewIconMenu.Event.AddNotExistListener(1, CrewRoleIconOnHoverEnter);
			_crewIconMenu.Event.AddNotExistListener(2, CrewRoleIconOnHoverExit);
			_crewIconMenu.Event.AddNotExistListener(5, CrewRoleLongPress);
			_teamMouseHandler.Event.AddNotExistListener(3, TeamRoleIconOnClick);
			_teamMouseHandler.Event.AddNotExistListener(4, TeamRoleIconOnDrop);
			_teamMouseHandler.Event.AddNotExistListener(1, TeamRoleIconOnHoverEnter);
			_teamMouseHandler.Event.AddNotExistListener(2, TeamRoleIconOnHoverExit);
			_teamMouseHandler.Event.AddNotExistListener(5, CrewRoleLongPress);
			SingletonBase<PlayerConquering>.Instance.Event.AddNotExistListener(7, TeamEditted);
		}

		private void RemoveEvent()
		{
			_crewIconMenu.Event.RemoveListener(3, CrewRoleIconOnClick);
			_crewIconMenu.Event.RemoveListener(4, CrewRoleIconOnDrop);
			_crewIconMenu.Event.RemoveListener(1, CrewRoleIconOnHoverEnter);
			_crewIconMenu.Event.RemoveListener(2, CrewRoleIconOnHoverExit);
			_crewIconMenu.Event.RemoveListener(5, CrewRoleLongPress);
			_teamMouseHandler.Event.RemoveListener(3, TeamRoleIconOnClick);
			_teamMouseHandler.Event.RemoveListener(4, TeamRoleIconOnDrop);
			_teamMouseHandler.Event.RemoveListener(1, TeamRoleIconOnHoverEnter);
			_teamMouseHandler.Event.RemoveListener(2, TeamRoleIconOnHoverExit);
			_teamMouseHandler.Event.RemoveListener(5, CrewRoleLongPress);
			SingletonBase<PlayerConquering>.Instance.Event.RemoveListener(7, TeamEditted);
		}
	}
}
