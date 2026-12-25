#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Common.Dropdown;
using Game.Gui.Component.Role;
using Game.Gui.Component.Role.Rule;
using Game.Gui.Panel;
using Game.Player.Role;
using Game.Player.Trigger;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	[Serializable]
	public class EditTeam : MonoBehaviour
	{
		private const string c_helper_manual_btn_path = "Starter/Sprite_bgTitleAid/Button_Instructions";

		private const int c_helper_manual_title_id = 2001386;

		private const int c_helper_manual_desc_id = 4739;

		private const int c_atker_count = 4;

		private const int c_sup_count = 4;

		private const int c_atk_order_max = 3;

		[SerializeField]
		private UIButton _btnConfirm;

		[SerializeField]
		private UIButton _btnOpenCrew;

		[SerializeField]
		private UILabel _teamScore;

		[SerializeField]
		private UIGrid _atkGrid;

		[SerializeField]
		private UIGrid _supGrid;

		[SerializeField]
		private GameObject _atkBtnObj;

		[SerializeField]
		private GameObject _supBtnObj;

		[SerializeField]
		private UIDropdown _teamSelectDrop;

		[SerializeField]
		private UIRoleIconMenu _crewIconMenu;

		[SerializeField]
		private List<UIRoleIcon> _teamIconList;

		[SerializeField]
		private UIRoleIconMouseHandler _teamMouseHandler;

		[SerializeField]
		private RoleJobChecker _roleJobChecker;

		[SerializeField]
		private List<int> _crewToTeamTriggerIDs;

		public ClickStatus clickStatus;

		public bool alwaysEditable;

		private readonly Color _TEAM_SCORE_COLOR_RED = Color.red;

		private readonly Color _TEAM_SCORE_COLOR_WHITE = Color.white;

		private Action _teamCompiledAction;

		private bool _sendingTeamEditRpc;

		private bool _sendingRoleOffShipRpc;

		private string _newMemberRoleUID;

		private string _swappedRoleUID;

		private int _teamScoreThreshold;

		private EditTeamRule _rule = new EditTeamRule();

		private bool _isSamRowSwap;

		private Dictionary<string, bool> _oriLockStatus = new Dictionary<string, bool>();

		public int TeamSelect { get; set; }

		private void Awake()
		{
			if (_btnConfirm != null)
			{
				UIEventListener.Get(_btnConfirm.gameObject).onClick = TeamCompileButtonOnClick;
			}
			if (_btnOpenCrew != null)
			{
				UIEventListener.Get(_btnOpenCrew.gameObject).onClick = OpenCrewOnClick;
			}
			Transform transform = base.transform.FindChild("Starter/Sprite_bgTitleAid/Button_Instructions");
			if ((bool)transform)
			{
				UIEventListener.Get(transform.gameObject).onClick = OpenHelperManual;
			}
			if ((bool)_teamSelectDrop)
			{
				_teamSelectDrop.OnSelectCb = OnTeamSelect;
			}
		}

		private void OnEnable()
		{
			TeamSelect = SingletonBase<PlayerRole>.Instance.TeamSelect;
			AddEvent();
			Reset();
			SetOriginalLockStatus();
			if (_btnOpenCrew != null)
			{
				_btnOpenCrew.gameObject.SetGoActive(bActive: true);
				_btnConfirm.gameObject.SetGoActive(bActive: false);
			}
			Timing.RunCoroutine(RefreshConfirmButtonAfterAFrame());
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				if (TeamSelect != SingletonBase<PlayerRole>.Instance.TeamSelect)
				{
					SingletonBase<PlayerRole>.Instance.SelectTeam(TeamSelect);
				}
				RemoveEvent();
			}
		}

		public void CreateAllBtn()
		{
			if ((bool)_atkBtnObj && (bool)_supBtnObj && (bool)_atkGrid && (bool)_supGrid && _teamIconList.Count != 8)
			{
				for (int i = 0; i < 4; i++)
				{
					GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(_atkBtnObj);
					gameObject.transform.SetParent(_atkGrid.transform);
					gameObject.transform.localScale = Vector3.one;
					gameObject.gameObject.SetGoActive(bActive: true);
					_teamIconList.Add(gameObject.GetComponent<UIRoleIcon>());
				}
				for (int j = 0; j < 4; j++)
				{
					GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(_supBtnObj);
					gameObject.transform.SetParent(_supGrid.transform);
					gameObject.transform.localScale = Vector3.one;
					gameObject.gameObject.SetGoActive(bActive: true);
					_teamIconList.Add(gameObject.GetComponent<UIRoleIcon>());
				}
			}
		}

		public void SetLockStatus(bool isLockStatus)
		{
		}

		public void SetClickStatus(ClickStatus status)
		{
			clickStatus = status;
		}

		public bool CheckIsChanged()
		{
			List<string> teamRoleUIDs = GetTeamRoleUIDs();
			for (int i = 0; i < _teamIconList.Count; i++)
			{
				string text = ((i >= teamRoleUIDs.Count) ? null : teamRoleUIDs[i]);
				string text2 = ((_teamIconList[i].UIRole == null || _teamIconList[i].UIRole.Role == null) ? null : _teamIconList[i].UIRole.Role.uid);
				if (text != text2)
				{
					return true;
				}
			}
			return false;
		}

		public void CheckAndSetLocked()
		{
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			for (int i = 0; i < _crewIconMenu.UIRoleDataPool.Count; i++)
			{
				string uid = _crewIconMenu.UIRoleDataPool[i].Role.uid;
				bool locked = _crewIconMenu.UIRoleDataPool[i].Role.locked;
				bool flag = _oriLockStatus[uid];
				if (locked != flag)
				{
					dictionary.Add(uid, locked);
				}
			}
			if (dictionary.Count > 0)
			{
				SingletonBase<PlayerRole>.Instance.SetLocked(dictionary);
			}
		}

		public void SendTeamCompileRpc(Action action)
		{
			_teamCompiledAction = action;
			SendEditTeamRpc();
		}

		public void SetTeamScoreThreshold(int threshold)
		{
			_teamScoreThreshold = threshold;
			UpdateTeamScoreLabel();
		}

		public void ResetUI()
		{
			if (base.isActiveAndEnabled)
			{
				Reset();
			}
		}

		private void SendEditTeamRpc()
		{
			if (_sendingTeamEditRpc)
			{
				return;
			}
			_sendingTeamEditRpc = true;
			OpenLoadingMinor();
			string[] array = new string[4];
			string[] array2 = new string[4];
			for (int i = 0; i < _teamIconList.Count; i++)
			{
				if (_teamIconList[i].UIRole != null && _teamIconList[i].UIRole.Role != null)
				{
					if (i < 4)
					{
						array[i] = _teamIconList[i].UIRole.Role.uid;
					}
					else
					{
						array2[i - 4] = _teamIconList[i].UIRole.Role.uid;
					}
				}
			}
			SingletonBase<PlayerRole>.Instance.SelectTeam(TeamSelect);
			SingletonBase<PlayerRole>.Instance.SetTeamOrder(array, array2);
		}

		private void SendRoleOffShipRpc()
		{
			if (!_sendingRoleOffShipRpc)
			{
				_sendingRoleOffShipRpc = true;
				OpenLoadingMinor();
				RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_newMemberRoleUID);
				if (role == null)
				{
					Log.Error("Can not find role with UID {0}", _newMemberRoleUID);
				}
				else
				{
					Dictionary<int, RoleBehavior> dictionary = new Dictionary<int, RoleBehavior>();
					dictionary.Add(SingletonBase<PlayerRole>.Instance.GetRolePid(role.uid), RoleBehavior.None);
					SingletonBase<PlayerRole>.Instance.OnOffShip(dictionary);
				}
			}
		}

		private void EditTeamReceived(RoleEvent evt)
		{
			if (_sendingTeamEditRpc)
			{
				_sendingTeamEditRpc = false;
				CloseLoadingMinor();
				BR.GSceneMgr.ShowConfirmMsg(1024, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				if (_teamCompiledAction != null)
				{
					_teamCompiledAction();
				}
				Reset();
				CheckPanelMenuButtonNotify();
				ActivateTeamUIMoveItem(active: true);
			}
		}

		private void SetLogisticsReceived(RoleEvent evt)
		{
			if (_sendingRoleOffShipRpc)
			{
				_sendingRoleOffShipRpc = false;
				CloseLoadingMinor();
			}
		}

		private void SetLockedReceived(RoleEvent evt)
		{
			SetOriginalLockStatus();
			if (_teamIconList.Count != 0)
			{
				int page = _crewIconMenu.Page;
				_crewIconMenu.UpdateRoleData(_rule);
				_crewIconMenu.SetPage(page);
				for (int i = 0; i < _teamIconList.Count; i++)
				{
					_teamIconList[i].Refresh();
				}
			}
		}

		private void AvatarChangingReceived(RoleEvent evt)
		{
			ServerAvatarChangingEventArgs serverAvatarChangingEventArgs = (ServerAvatarChangingEventArgs)evt.EventArgs;
			string roleUID = serverAvatarChangingEventArgs.RoleUID;
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(roleUID);
			for (int i = 0; i < _teamIconList.Count; i++)
			{
				if (_teamIconList[i].UIRole.Role != null && _teamIconList[i].UIRole.Role.uid == roleUID)
				{
					UIRoleData uIRoleDataForTeam = _rule.GetUIRoleDataForTeam(role, i);
					_teamIconList[i].SetData(uIRoleDataForTeam);
					_rule.TeamRoles[i] = role;
					break;
				}
			}
			int page = _crewIconMenu.Page;
			_crewIconMenu.UpdateRoleData(_rule);
			_crewIconMenu.SetPage(page);
		}

		private void CrewRoleIconOnClick(UIRoleIconEvent evt)
		{
			if (clickStatus == ClickStatus.LockChar)
			{
				ChangeRoleLockStatus(evt.Icon);
			}
			else if (clickStatus == ClickStatus.CharInfo)
			{
				ShowInCrewCharInfo(evt.Icon);
			}
		}

		private void CrewRoleIconOnDrop(UIRoleIconEvent evt)
		{
			CrewToTeam(evt);
		}

		private void TeamRoleIconOnClick(UIRoleIconEvent evt)
		{
			if (clickStatus == ClickStatus.LockChar)
			{
				ChangeRoleLockStatus(evt.Icon);
			}
			else if (clickStatus == ClickStatus.CharInfo)
			{
				ShowInTeamCharInfo(evt.Icon);
			}
		}

		private void TeamRoleIconOnDrop(UIRoleIconEvent evt)
		{
			TeamToCrew(evt);
		}

		private void TeamCompileButtonOnClick(GameObject go)
		{
			_teamCompiledAction = null;
			SendEditTeamRpc();
		}

		private void OpenCrewOnClick(GameObject go)
		{
			if (!alwaysEditable)
			{
				ActivateTeamUIMoveItem(active: true);
			}
			if (_btnOpenCrew != null)
			{
				_btnOpenCrew.gameObject.SetGoActive(bActive: false);
				_btnConfirm.gameObject.SetGoActive(bActive: true);
				Timing.RunCoroutine(RefreshConfirmButtonAfterAFrame());
			}
		}

		private void Reset()
		{
			ResetTeamRoles();
			ResetCrewRoles();
			UpdateTeamScoreLabel();
			ActivateConfirmButton();
			ActivateTeamUIMoveItem(alwaysEditable);
		}

		private void ResetCrewRoles()
		{
			if (clickStatus == ClickStatus.CharInfo)
			{
				_crewIconMenu.UpdateRoleData(_rule);
			}
		}

		private void ResetTeamRoles()
		{
			if ((bool)_teamSelectDrop)
			{
				_teamSelectDrop.ID = TeamSelect;
			}
			List<RoleData>[] teamRoles = SingletonBase<PlayerRole>.Instance.GetTeamRoles(TeamSelect);
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < teamRoles.Length; i++)
			{
				for (int j = 0; j < teamRoles[i].Count; j++)
				{
					list.Add(teamRoles[i][j]);
				}
			}
			for (int k = 0; k < _teamIconList.Count; k++)
			{
				RoleData roledata = ((k >= list.Count) ? null : list[k]);
				UIRoleData uIRoleDataForTeam = _rule.GetUIRoleDataForTeam(roledata, k);
				_teamIconList[k].SetData(uIRoleDataForTeam);
			}
			_rule.TeamRoles = list;
		}

		private void ResetTeamSupAddValue()
		{
			for (int i = 0; i < 4 && _teamIconList[i].UIRole != null; i++)
			{
				RoleData role = _teamIconList[i].UIRole.Role;
				if (role != null)
				{
					RoleData role2 = _teamIconList[i + 4].UIRole.Role;
					RoleUtil.CalculateAndSetSupAddValue(role, role2);
				}
			}
		}

		private void UpdateInfo()
		{
			UpdateTeam();
			UpdateTeamScoreLabel();
			int page = _crewIconMenu.Page;
			_crewIconMenu.UpdateRoleData(_rule);
			_crewIconMenu.SetPage(page);
			ActivateConfirmButton();
			ActivateTeamUIMoveItem(active: true);
		}

		private void UpdateTeam()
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
			_rule.TeamRoles = list;
		}

		private void CrewToTeam(UIRoleIconEvent evt)
		{
			if (evt.DropTarget == null)
			{
				return;
			}
			UIRoleIcon icon = evt.Icon;
			UIRoleIcon component = evt.DropTarget.GetComponent<UIRoleIcon>();
			if (component == null || component.UIRole == null)
			{
				return;
			}
			int roleOrderA = -1;
			for (int i = 0; i < _teamIconList.Count; i++)
			{
				if (component == _teamIconList[i])
				{
					roleOrderA = i;
					break;
				}
			}
			for (int j = 0; j < _crewIconMenu.UIRoleIcons.Count; j++)
			{
				if (component == _crewIconMenu.UIRoleIcons[j])
				{
					return;
				}
			}
			if ((component.UIRole.Role != null) ? SwapRoleFromTeamToCrew(component, icon.UIRole) : AddRoleToTeam(component, icon))
			{
				SetAddValueOnSwapTeamToCrew(roleOrderA, icon.UIRole.Role);
			}
			UpdateInfo();
		}

		private void TeamToCrew(UIRoleIconEvent evt)
		{
			UIRoleIcon uIRoleIcon = ((!(evt.DropTarget != null)) ? null : evt.DropTarget.GetComponent<UIRoleIcon>());
			UIRoleIcon icon = evt.Icon;
			int num = -1;
			int num2 = -1;
			if (uIRoleIcon != null)
			{
				bool flag = false;
				for (int i = 0; i < _teamIconList.Count; i++)
				{
					if (_teamIconList[i].UIRole == icon.UIRole)
					{
						num = i;
						continue;
					}
					if (_teamIconList[i].UIRole == uIRoleIcon.UIRole)
					{
						flag = true;
						num2 = i;
					}
					if (num != -1 && num2 != -1)
					{
						break;
					}
				}
				if (flag)
				{
					SetAddValueOnSwapInTeam(num, num2);
					if (!_isSamRowSwap)
					{
						SetAddValueOnSwapInTeam(num2, num);
					}
					SwapRoleInTeam(icon, uIRoleIcon);
				}
				else if (SwapRoleFromTeamToCrew(icon, uIRoleIcon.UIRole))
				{
					SetAddValueOnSwapTeamToCrew(num, uIRoleIcon.UIRole.Role);
				}
			}
			else
			{
				for (int j = 0; j < _teamIconList.Count; j++)
				{
					if (_teamIconList[j].UIRole == icon.UIRole)
					{
						num = j;
						break;
					}
				}
				SetAddValueOnRemove(num);
				RemoveRoleFromTeam(icon);
			}
			UpdateInfo();
		}

		private bool AddRoleToTeam(UIRoleIcon teamRoleIcon, UIRoleIcon crewRoleIcon)
		{
			EditTeamRule.OperationStatus addToTeamStatus = _rule.GetAddToTeamStatus(crewRoleIcon.UIRole.Role);
			if (!CheckStatusAndShowMessage(addToTeamStatus))
			{
				return false;
			}
			_newMemberRoleUID = crewRoleIcon.UIRole.Role.uid;
			_swappedRoleUID = null;
			teamRoleIcon.SetData(_rule.GetUIRoleDataForTeam(crewRoleIcon.UIRole.Role));
			CheckHasJob();
			SendCrewToTeamTriggerIDs();
			return true;
		}

		private void RemoveRoleFromTeam(UIRoleIcon teamRoleIcon)
		{
			EditTeamRule.OperationStatus removeFromTeamStatus = _rule.GetRemoveFromTeamStatus(teamRoleIcon.UIRole.Role);
			if (CheckStatusAndShowMessage(removeFromTeamStatus))
			{
				teamRoleIcon.SetData(_rule.GetUIRoleDataForTeam(null));
			}
		}

		private void SwapRoleInTeam(UIRoleIcon teamRoleIconA, UIRoleIcon teamRoleIconB)
		{
			UIRoleData uIRole = teamRoleIconA.UIRole;
			teamRoleIconA.SetData(teamRoleIconB.UIRole);
			teamRoleIconB.SetData(uIRole);
		}

		private bool SwapRoleFromTeamToCrew(UIRoleIcon teamRoleIcon, UIRoleData crewRoleData)
		{
			EditTeamRule.OperationStatus swapRoleStatus = _rule.GetSwapRoleStatus(teamRoleIcon.UIRole.Role, crewRoleData.Role);
			if (!CheckStatusAndShowMessage(swapRoleStatus))
			{
				return false;
			}
			_newMemberRoleUID = crewRoleData.Role.uid;
			_swappedRoleUID = teamRoleIcon.UIRole.Role.uid;
			teamRoleIcon.SetData(_rule.GetUIRoleDataForTeam(crewRoleData.Role));
			CheckHasJob();
			return true;
		}

		private void SetAddValueOnSwapInTeam(int RoleOrderA, int RoleOrderB)
		{
			if (_teamIconList[RoleOrderB].UIRole.Role == null)
			{
				SetAddValueOnSwapInTeamSpace(RoleOrderA);
				_isSamRowSwap = true;
				return;
			}
			int index;
			int index2;
			if (IsAtkRole(RoleOrderA))
			{
				if (RoleOrderA + 4 == RoleOrderB)
				{
					_isSamRowSwap = true;
					index = RoleOrderA;
				}
				else
				{
					_isSamRowSwap = false;
					index = RoleOrderA + 4;
				}
				index2 = RoleOrderB;
			}
			else
			{
				if (RoleOrderA - 4 == RoleOrderB)
				{
					_isSamRowSwap = true;
					index2 = RoleOrderA;
				}
				else
				{
					_isSamRowSwap = false;
					index2 = RoleOrderA - 4;
				}
				index = RoleOrderB;
			}
			RoleData role = _teamIconList[index2].UIRole.Role;
			RoleData role2 = _teamIconList[index].UIRole.Role;
			RoleUtil.CalculateAndSetSupAddValue(role, role2);
			RoleUtil.ResetRoleDummySupAddValue(role2);
		}

		private void SetAddValueOnSwapInTeamSpace(int RoleOrderA)
		{
			int teamRoleCount = GetTeamRoleCount();
			if (RoleOrderA == teamRoleCount - 1)
			{
				return;
			}
			if (IsAtkRole(RoleOrderA))
			{
				Log.Debug("----- {0}", teamRoleCount);
				if (teamRoleCount <= 4)
				{
					return;
				}
				for (int i = 0; i < 4; i++)
				{
					int index = ((i < RoleOrderA) ? i : (i + 1));
					int num = i + 4 + 1;
					if (num == teamRoleCount)
					{
						num = RoleOrderA;
					}
					RoleData role = _teamIconList[index].UIRole.Role;
					RoleData supRoleData = ((num < 8) ? _teamIconList[num].UIRole.Role : null);
					RoleUtil.CalculateAndSetSupAddValue(role, supRoleData);
				}
			}
			else
			{
				Log.Debug("----- {0}", teamRoleCount);
				for (int j = RoleOrderA; j < teamRoleCount; j++)
				{
					int num = ((j != teamRoleCount - 1) ? (j + 1) : RoleOrderA);
					int index = j - 4;
					RoleData role = _teamIconList[index].UIRole.Role;
					RoleData supRoleData = _teamIconList[num].UIRole.Role;
					RoleUtil.CalculateAndSetSupAddValue(role, supRoleData);
				}
			}
		}

		private void SetAddValueOnSwapTeamToCrew(int RoleOrderA, RoleData crewRoleData)
		{
			int teamRoleCount = GetTeamRoleCount();
			if (teamRoleCount >= 4)
			{
				RoleData atkRoleData;
				RoleData roleData;
				if (IsAtkRole(RoleOrderA))
				{
					int index = RoleOrderA + 4;
					atkRoleData = crewRoleData;
					roleData = _teamIconList[index].UIRole.Role;
				}
				else
				{
					RoleOrderA = ((_teamIconList[RoleOrderA].UIRole.Role != null) ? RoleOrderA : teamRoleCount);
					int index2 = RoleOrderA - 4;
					atkRoleData = _teamIconList[index2].UIRole.Role;
					roleData = crewRoleData;
				}
				RoleUtil.CalculateAndSetSupAddValue(atkRoleData, roleData);
				RoleUtil.ResetRoleDummySupAddValue(roleData);
			}
		}

		private void SetAddValueOnRemove(int RoleOrderA)
		{
			int num = 0;
			if (IsAtkRole(RoleOrderA))
			{
				num = 4;
				RoleData role;
				for (int i = 0; i < num; i++)
				{
					int index = ((i >= RoleOrderA) ? (i + 1) : i);
					int num2 = i + 4 + 1;
					role = _teamIconList[index].UIRole.Role;
					if (role == null)
					{
						break;
					}
					if (num2 >= 8)
					{
						RoleUtil.ResetRoleDummySupAddValue(role);
						continue;
					}
					RoleData role2 = _teamIconList[num2].UIRole.Role;
					RoleUtil.CalculateAndSetSupAddValue(role, role2);
				}
				role = _teamIconList[RoleOrderA].UIRole.Role;
				RoleUtil.ResetRoleDummySupAddValue(role);
				return;
			}
			num = 8;
			for (int j = RoleOrderA; j < num; j++)
			{
				int index = j - 4;
				int num2 = j + 1;
				RoleData role = _teamIconList[index].UIRole.Role;
				if (num2 >= 8)
				{
					RoleUtil.ResetRoleDummySupAddValue(role);
					continue;
				}
				RoleData role2 = _teamIconList[num2].UIRole.Role;
				RoleUtil.CalculateAndSetSupAddValue(role, role2);
			}
		}

		private bool IsAtkRole(int roleOrder)
		{
			if (roleOrder > 3)
			{
				return false;
			}
			return true;
		}

		private bool CheckStatusAndShowMessage(EditTeamRule.OperationStatus status)
		{
			switch (status)
			{
			case EditTeamRule.OperationStatus.InExpedition:
				BR.GSceneMgr.ShowConfirmMsg(1223, null);
				break;
			case EditTeamRule.OperationStatus.NonRegular:
				BR.GSceneMgr.ShowConfirmMsg(1205, null);
				break;
			case EditTeamRule.OperationStatus.IsKizunaMember:
				BR.GSceneMgr.ShowConfirmMsg(1224, null);
				break;
			case EditTeamRule.OperationStatus.TeamSlotFull:
				BR.GSceneMgr.ShowConfirmMsg(1153, null);
				break;
			}
			return status == EditTeamRule.OperationStatus.Pass;
		}

		private void CheckHasJob()
		{
			if (!(_roleJobChecker == null) && !string.IsNullOrEmpty(_newMemberRoleUID))
			{
				List<string> list = new List<string>();
				list.Add(_newMemberRoleUID);
				_roleJobChecker.StartCheckAfterConfirm(list.ToArray(), ExecuteCancellingRoleJob, AbortCancellingRoleJob);
			}
		}

		private void SendCrewToTeamTriggerIDs()
		{
			for (int i = 0; i < _crewToTeamTriggerIDs.Count; i++)
			{
				if (TriggerUtil.IsTriggerable(_crewToTeamTriggerIDs[i]))
				{
					SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(_crewToTeamTriggerIDs[i], bCheckTriggerable: false);
				}
			}
		}

		private void ExecuteCancellingRoleJob()
		{
			SendRoleOffShipRpc();
		}

		private void AbortCancellingRoleJob()
		{
			UIRoleIcon uIRoleIcon = null;
			for (int i = 0; i < _teamIconList.Count; i++)
			{
				if (_teamIconList[i].UIRole != null && _teamIconList[i].UIRole.Role != null && _teamIconList[i].UIRole.Role.uid == _newMemberRoleUID)
				{
					uIRoleIcon = _teamIconList[i];
					break;
				}
			}
			if (uIRoleIcon == null)
			{
				Log.Error("Can not revert");
				return;
			}
			int num = -1;
			for (int j = 0; j < _teamIconList.Count; j++)
			{
				if (uIRoleIcon == _teamIconList[j])
				{
					num = j;
					break;
				}
			}
			UIRoleData uIRoleData = null;
			for (int k = 0; k < _crewIconMenu.UIRoleDataPool.Count; k++)
			{
				RoleData role = _crewIconMenu.UIRoleDataPool[k].Role;
				if (role != null && role.uid == _swappedRoleUID)
				{
					uIRoleData = _crewIconMenu.GetUIRoleData(role);
					break;
				}
			}
			if (uIRoleData != null)
			{
				SetAddValueOnSwapTeamToCrew(num, uIRoleData.Role);
				SwapRoleFromTeamToCrew(uIRoleIcon, uIRoleData);
			}
			else
			{
				SetAddValueOnRemove(num);
				RemoveRoleFromTeam(uIRoleIcon);
			}
			UpdateInfo();
		}

		private void UpdateTeamScoreLabel()
		{
			List<RoleData> teamRoleDataList = GetTeamRoleDataList();
			int teamScore = RoleUtil.GetTeamScore(teamRoleDataList);
			if (_teamScore != null)
			{
				_teamScore.text = $"{teamScore}";
				_teamScore.color = ((teamScore < _teamScoreThreshold) ? _TEAM_SCORE_COLOR_RED : _TEAM_SCORE_COLOR_WHITE);
			}
		}

		private void ActivateConfirmButton()
		{
			if ((bool)_btnConfirm)
			{
				_btnConfirm.isEnabled = CheckIsChanged();
			}
		}

		private void ShowInCrewCharInfo(UIRoleIcon roleIcon)
		{
			if (roleIcon == null || roleIcon.UIRole == null || roleIcon.UIRole.Role == null)
			{
				return;
			}
			List<RoleData> roleDataList = GetCrewRoleDataList();
			int index = -1;
			for (int i = 0; i < roleDataList.Count; i++)
			{
				if (roleDataList[i] == roleIcon.UIRole.Role)
				{
					index = i;
				}
			}
			if (index == -1)
			{
				Log.Warn("Unexpected index to show character information");
				return;
			}
			PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, delegate
			{
				PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
				panel.SetRoleList(roleDataList, index, DisplayType.Normal);
			});
		}

		private void ShowInTeamCharInfo(UIRoleIcon roleIcon)
		{
			if (roleIcon == null || roleIcon.UIRole == null || roleIcon.UIRole.Role == null)
			{
				return;
			}
			List<RoleData> roleDataList = GetTeamRoleDataList();
			int index = -1;
			for (int i = 0; i < roleDataList.Count; i++)
			{
				if (roleDataList[i] == roleIcon.UIRole.Role)
				{
					index = i;
				}
			}
			if (index == -1)
			{
				Log.Warn("Unexpected index to show character information");
				return;
			}
			PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, delegate
			{
				PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
				panel.SetRoleList(roleDataList, index, DisplayType.Normal);
			});
		}

		private List<string> GetTeamRoleUIDs()
		{
			List<string> list = new List<string>();
			string[] teamStarters = SingletonBase<PlayerRole>.Instance.GetTeamStarters(TeamSelect);
			for (int i = 0; i < teamStarters.Length; i++)
			{
				if (!string.IsNullOrEmpty(teamStarters[i]))
				{
					list.Add(teamStarters[i]);
				}
			}
			string[] teamSubstitues = SingletonBase<PlayerRole>.Instance.GetTeamSubstitues(TeamSelect);
			for (int j = 0; j < teamSubstitues.Length; j++)
			{
				if (!string.IsNullOrEmpty(teamSubstitues[j]))
				{
					list.Add(teamSubstitues[j]);
				}
			}
			return list;
		}

		private int GetTeamRoleCount()
		{
			int num = 0;
			for (int i = 0; i < _teamIconList.Count; i++)
			{
				if (_teamIconList[i].UIRole != null && _teamIconList[i].UIRole.Role != null)
				{
					num++;
				}
			}
			return num;
		}

		private List<RoleData> GetCrewRoleDataList()
		{
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < _crewIconMenu.UIRoleDataPool.Count; i++)
			{
				list.Add(_crewIconMenu.UIRoleDataPool[i].Role);
			}
			return list;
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

		private void ActivateTeamUIMoveItem(bool active)
		{
			for (int i = 0; i < _teamIconList.Count; i++)
			{
				UIMoveItem component = _teamIconList[i].GetComponent<UIMoveItem>();
				component.enabled = active && _teamIconList[i].UIRole != null && _teamIconList[i].UIRole.Role != null;
			}
		}

		private void ChangeRoleLockStatus(UIRoleIcon roleIcon)
		{
			if (!(roleIcon == null) && roleIcon.UIRole != null && roleIcon.UIRole.Role != null)
			{
				roleIcon.UIRole.Role.locked = !roleIcon.UIRole.Role.locked;
				for (int i = 0; i < _teamIconList.Count; i++)
				{
					_teamIconList[i].Refresh();
				}
				for (int j = 0; j < _crewIconMenu.UIRoleIcons.Count; j++)
				{
					_crewIconMenu.UIRoleIcons[j].Refresh();
				}
			}
		}

		private void CheckPanelMenuButtonNotify()
		{
			PanelMenuBtn panel = BR.GCorePanelMgr.GetPanel<PanelMenuBtn>("panel_main_menubtn");
			int num = ((_rule.TeamRoles != null) ? _rule.TeamRoles.Count : 0);
			if (num < SingletonBase<PlayerRole>.Instance.GetTeamSlotCount())
			{
				panel.Event.Dispatch(3, new PanelMenuBtnEvent(7));
			}
			else
			{
				panel.Event.Dispatch(4, new PanelMenuBtnEvent(7));
			}
		}

		private void SetOriginalLockStatus()
		{
			_oriLockStatus = new Dictionary<string, bool>();
			foreach (RoleData value in SingletonBase<PlayerRole>.Instance.RolePool.Values)
			{
				string uid = value.uid;
				bool locked = value.locked;
				_oriLockStatus.Add(uid, locked);
			}
		}

		private IEnumerator<float> RefreshConfirmButtonAfterAFrame()
		{
			yield return Timing.WaitForOneFrame;
			ActivateConfirmButton();
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("EditTeam");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("EditTeam");
		}

		private void OnTeamSelect(int teamIndex)
		{
			if (teamIndex != TeamSelect)
			{
				if (CheckIsChanged())
				{
					BR.GSceneMgr.ShowConfirmCacelMsg(1023, Confirm, Cancel, UnitSettingOption.ParamInt(teamIndex));
				}
				else
				{
					TeamSelect = teamIndex;
					Reset();
				}
			}
		}

		private void Confirm(UnitSettingOption[] param)
		{
			SendEditTeamRpc();
			ParamUnitSettingOption<int> paramUnitSettingOption = UnitSettingOption.FindOption(param, "int_param") as ParamUnitSettingOption<int>;
			TeamSelect = paramUnitSettingOption.paramLists[0];
		}

		private void Cancel(UnitSettingOption[] param)
		{
			ParamUnitSettingOption<int> paramUnitSettingOption = UnitSettingOption.FindOption(param, "int_param") as ParamUnitSettingOption<int>;
			TeamSelect = paramUnitSettingOption.paramLists[0];
			Reset();
		}

		private void AddEvent()
		{
			_crewIconMenu.Event.AddNotExistListener(3, CrewRoleIconOnClick);
			_crewIconMenu.Event.AddNotExistListener(4, CrewRoleIconOnDrop);
			if ((bool)_teamMouseHandler)
			{
				_teamMouseHandler.Event.AddNotExistListener(3, TeamRoleIconOnClick);
				_teamMouseHandler.Event.AddNotExistListener(4, TeamRoleIconOnDrop);
			}
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(4, EditTeamReceived);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(5, SetLogisticsReceived);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(11, SetLockedReceived);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(19, AvatarChangingReceived);
		}

		private void RemoveEvent()
		{
			_crewIconMenu.Event.RemoveExistListener(3, CrewRoleIconOnClick);
			_crewIconMenu.Event.RemoveExistListener(4, CrewRoleIconOnDrop);
			if ((bool)_teamMouseHandler)
			{
				_teamMouseHandler.Event.RemoveExistListener(3, TeamRoleIconOnClick);
				_teamMouseHandler.Event.RemoveExistListener(4, TeamRoleIconOnDrop);
			}
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(4, EditTeamReceived);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(5, SetLogisticsReceived);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(11, SetLockedReceived);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(19, AvatarChangingReceived);
		}

		private void OnLaunchedHelperManual()
		{
			PanelCommonManual panel = BR.GCorePanelMgr.GetPanel<PanelCommonManual>();
			if ((bool)panel)
			{
				panel.SetManualTexts(2001386, 4739);
			}
		}

		private void OpenHelperManual(GameObject obj)
		{
			PanelUtil.CheckLaunchPanelBeforeDo("panel_common_manual", PanelAnchor.Center, PanelControlOption.ActivePanel, OnLaunchedHelperManual);
		}
	}
}
