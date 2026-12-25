#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.Dropdown;
using Game.Gui.Component.Role.Rule;
using Game.Gui.Panel;
using Game.Player.EndlessTower;
using Game.Player.Role;
using Game.Player.Session;
using Game.Player.Trigger;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIFormation : MonoBehaviour
	{
		private const int c_atker_count = 4;

		private const int c_sup_count = 4;

		private const int c_atk_order_max = 3;

		private const string c_helper_manual_btn_path = "Starter/Sprite_bgTitleAid/Button_Instructions";

		[HideInInspector]
		public UIRoleMenu uiRoleMenu;

		[SerializeField]
		private UILabel _teamScore;

		[SerializeField]
		private UIButton _btnConfirm;

		[SerializeField]
		private UIButton _btnOpenCrew;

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
		private List<int> _crewToTeamTriggerIDs;

		[SerializeField]
		private List<UIRoleSlot> _teamSlotList;

		[SerializeField]
		private RoleJobChecker _roleJobChecker;

		[SerializeField]
		private UIRoleSlotEvnetHandler _slotEvnetHandler;

		private readonly Color _TEAM_SCORE_COLOR_RED = Color.red;

		private readonly Color _TEAM_SCORE_COLOR_WHITE = Color.white;

		private bool _isSamRowSwap;

		private bool _sendingRoleOffShipRpc;

		private bool _sendingTeamEditRpc;

		private int _teamScoreThreshold;

		private string _swappedRoleUID;

		private string _newMemberRoleUID;

		private Action _teamCompiledAction;

		private EditTeamRule _rule = new EditTeamRule();

		public bool IsEndlessTower;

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
			if ((bool)_teamSelectDrop)
			{
				_teamSelectDrop.OnSelectCb = OnTeamSelect;
			}
			Transform transform = base.transform.FindChild("Starter/Sprite_bgTitleAid/Button_Instructions");
			if ((bool)transform)
			{
				UIEventListener.Get(transform.gameObject).onClick = OpenHelperManual;
			}
		}

		private void Start()
		{
		}

		private void OnEnable()
		{
			SingletonBase<PlayerRole>.Instance.CharInfoShowSupAddValue = true;
			TeamSelect = SingletonBase<PlayerRole>.Instance.TeamSelect;
			if (IsEndlessTower)
			{
				_teamSelectDrop.gameObject.SetGoActive(bActive: false);
				if (PanelEndlessTower.OpenGroupId < 0)
				{
					Debug.LogError("UIFormation, no OpenGroupId");
					return;
				}
			}
			else
			{
				_teamSelectDrop.gameObject.SetGoActive(bActive: true);
			}
			AddEvent();
			Reset();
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
				SingletonBase<PlayerRole>.Instance.CharInfoShowSupAddValue = false;
				if (!IsEndlessTower && TeamSelect != SingletonBase<PlayerRole>.Instance.TeamSelect)
				{
					SingletonBase<PlayerRole>.Instance.SelectTeam(TeamSelect);
				}
				RemoveEvent();
			}
		}

		private void AddEvent()
		{
			uiRoleMenu.RoleSlotHandler.AddEventListener(EventType.Press, (UIRoleSlot.BoolDelegate)CrewSlotOnPress);
			uiRoleMenu.RoleSlotHandler.AddEventListener(EventType.DragEnd, CrewSlotDragEnd);
			if ((bool)_slotEvnetHandler)
			{
				_slotEvnetHandler.AddEventListener(EventType.Press, (UIRoleSlot.BoolDelegate)TeamRoleSlotOnPress);
				_slotEvnetHandler.AddEventListener(EventType.LongPress, TeamRoleSlotOnLongPress);
				_slotEvnetHandler.AddEventListener(EventType.DragEnd, TeamRoleSlotDragEnd);
			}
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(4, EditTeamReceived);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(5, SetLogisticsReceived);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(11, SetLockedReceived);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(19, AvatarChangingReceived);
			SingletonBase<PlayerSession>.Instance.Event.AddNotExistListener(2, OnSessionLoggedInEvent);
		}

		private void RemoveEvent()
		{
			uiRoleMenu.RoleSlotHandler.RemoveEventListener(EventType.Press, (UIRoleSlot.BoolDelegate)CrewSlotOnPress);
			uiRoleMenu.RoleSlotHandler.RemoveEventListener(EventType.DragEnd, CrewSlotDragEnd);
			if ((bool)_slotEvnetHandler)
			{
				_slotEvnetHandler.RemoveEventListener(EventType.Press, (UIRoleSlot.BoolDelegate)TeamRoleSlotOnPress);
				_slotEvnetHandler.RemoveEventListener(EventType.LongPress, TeamRoleSlotOnLongPress);
				_slotEvnetHandler.RemoveEventListener(EventType.DragEnd, TeamRoleSlotDragEnd);
			}
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(4, EditTeamReceived);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(5, SetLogisticsReceived);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(11, SetLockedReceived);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(19, AvatarChangingReceived);
			SingletonBase<PlayerSession>.Instance.Event.RemoveExistListener(2, OnSessionLoggedInEvent);
		}

		public void CreateAllBtn()
		{
			if ((bool)_atkBtnObj && (bool)_supBtnObj && (bool)_atkGrid && (bool)_supGrid && _teamSlotList.Count != 8)
			{
				for (int i = 0; i < 4; i++)
				{
					GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(_atkBtnObj);
					gameObject.transform.SetParent(_atkGrid.transform);
					gameObject.transform.localScale = Vector3.one;
					gameObject.gameObject.SetGoActive(bActive: true);
					_teamSlotList.Add(gameObject.GetComponent<UIRoleSlot>());
				}
				for (int j = 0; j < 4; j++)
				{
					GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(_supBtnObj);
					gameObject.transform.SetParent(_supGrid.transform);
					gameObject.transform.localScale = Vector3.one;
					gameObject.gameObject.SetGoActive(bActive: true);
					_teamSlotList.Add(gameObject.GetComponent<UIRoleSlot>());
				}
			}
		}

		public bool CheckIsChanged()
		{
			List<string> teamRoleUIDs = GetTeamRoleUIDs();
			for (int i = 0; i < _teamSlotList.Count; i++)
			{
				string text = ((i >= teamRoleUIDs.Count) ? null : teamRoleUIDs[i]);
				string text2 = ((_teamSlotList[i].UIRole == null || _teamSlotList[i].UIRole.Role == null) ? null : _teamSlotList[i].UIRole.Role.uid);
				if (text != text2)
				{
					return true;
				}
			}
			return false;
		}

		public void ResetUI()
		{
			if (base.isActiveAndEnabled)
			{
				Reset();
			}
		}

		public void SetTeamScoreThreshold(int threshold)
		{
			_teamScoreThreshold = threshold;
			UpdateTeamScoreLabel();
		}

		public void SendTeamCompileRpc(Action action)
		{
			_teamCompiledAction = action;
			SendEditTeamRpc();
		}

		private void ExecuteCancellingRoleJob()
		{
			SendRoleOffShipRpc();
		}

		private void AbortCancellingRoleJob()
		{
			UIRoleSlot uIRoleSlot = null;
			for (int i = 0; i < _teamSlotList.Count; i++)
			{
				if (_teamSlotList[i].UIRole != null && _teamSlotList[i].UIRole.Role != null && _teamSlotList[i].UIRole.Role.uid == _newMemberRoleUID)
				{
					uIRoleSlot = _teamSlotList[i];
					break;
				}
			}
			if (uIRoleSlot == null)
			{
				Log.Error("Can not revert");
				return;
			}
			int num = -1;
			for (int j = 0; j < _teamSlotList.Count; j++)
			{
				if (uIRoleSlot == _teamSlotList[j])
				{
					num = j;
					break;
				}
			}
			UIRoleData uIRoleData = null;
			for (int k = 0; k < uiRoleMenu.UIRoleDataList.Count; k++)
			{
				RoleData role = uiRoleMenu.UIRoleDataList[k].Role;
				if (role != null && role.uid == _swappedRoleUID)
				{
					uIRoleData = uiRoleMenu.GetUIRoleData(role.uid);
					break;
				}
			}
			if (uIRoleData != null)
			{
				SetAddValueOnSwapTeamToCrew(num, uIRoleData.Role);
				SwapRoleFromTeamToCrew(uIRoleSlot, uIRoleData);
			}
			else
			{
				SetAddValueOnRemove(num);
				RemoveRoleFromTeam(uIRoleSlot);
			}
			UpdateInfo();
		}

		private bool IsAtkRole(int roleOrder)
		{
			if (roleOrder > 3)
			{
				return false;
			}
			return true;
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

		private int GetTeamRoleCount()
		{
			int num = 0;
			for (int i = 0; i < _teamSlotList.Count; i++)
			{
				if (_teamSlotList[i].UIRole != null && _teamSlotList[i].UIRole.Role != null)
				{
					num++;
				}
			}
			return num;
		}

		private List<RoleData> GetCrewRoleDataList()
		{
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < uiRoleMenu.UIRoleDataList.Count; i++)
			{
				list.Add(uiRoleMenu.UIRoleDataList[i].Role);
			}
			return list;
		}

		private List<RoleData> GetTeamRoleDataList()
		{
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < _teamSlotList.Count; i++)
			{
				if (_teamSlotList[i].UIRole != null && _teamSlotList[i].UIRole.Role != null)
				{
					list.Add(_teamSlotList[i].UIRole.Role);
				}
			}
			return list;
		}

		private List<string> GetTeamRoleUIDs()
		{
			List<string> list = new List<string>();
			if (IsEndlessTower)
			{
				string[] teamRoleUIDs = SingletonBase<PlayerEndlessTower>.Instance.GetTeamRoleUIDs();
				for (int i = 0; i < teamRoleUIDs.Length; i++)
				{
					list.Add(teamRoleUIDs[i]);
				}
			}
			else
			{
				string[] teamStarters = SingletonBase<PlayerRole>.Instance.GetTeamStarters(TeamSelect);
				for (int j = 0; j < teamStarters.Length; j++)
				{
					if (!string.IsNullOrEmpty(teamStarters[j]))
					{
						list.Add(teamStarters[j]);
					}
				}
				string[] teamSubstitues = SingletonBase<PlayerRole>.Instance.GetTeamSubstitues(TeamSelect);
				for (int k = 0; k < teamSubstitues.Length; k++)
				{
					if (!string.IsNullOrEmpty(teamSubstitues[k]))
					{
						list.Add(teamSubstitues[k]);
					}
				}
			}
			return list;
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("EditTeam");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("EditTeam");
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
			case EditTeamRule.OperationStatus.NotFitLimitType:
				BR.GSceneMgr.ShowConfirmMsg(200011716, null);
				break;
			}
			return status == EditTeamRule.OperationStatus.Pass;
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

		private IEnumerator<float> RefreshConfirmButtonAfterAFrame()
		{
			yield return Timing.WaitForOneFrame;
			ActivateConfirmButton();
		}

		private void Reset()
		{
			ResetTeamRoles();
			ResetCrewRoles();
			UpdateTeamScoreLabel();
			ActivateConfirmButton();
		}

		private void ResetTeamRoles()
		{
			List<RoleData> list = new List<RoleData>();
			if (IsEndlessTower)
			{
				list = SingletonBase<PlayerEndlessTower>.Instance.GetTeamRoles();
			}
			else
			{
				if ((bool)_teamSelectDrop)
				{
					_teamSelectDrop.ID = TeamSelect;
				}
				List<RoleData>[] teamRoles = SingletonBase<PlayerRole>.Instance.GetTeamRoles(TeamSelect);
				for (int i = 0; i < teamRoles.Length; i++)
				{
					for (int j = 0; j < teamRoles[i].Count; j++)
					{
						list.Add(teamRoles[i][j]);
					}
				}
			}
			for (int k = 0; k < _teamSlotList.Count; k++)
			{
				RoleData roledata = ((k >= list.Count) ? null : list[k]);
				UIRoleData uIRoleDataForTeam = _rule.GetUIRoleDataForTeam(roledata, k);
				_teamSlotList[k].ResetTeamRole();
				if (k < 4)
				{
					int num = k + 4;
					RoleData supRoleData = ((num >= list.Count) ? null : list[num]);
					RoleUtil.CalculateAndSetSupAddValue(uIRoleDataForTeam.Role, supRoleData);
				}
				_teamSlotList[k].SetData(uIRoleDataForTeam, k);
			}
			_rule.TeamRoles = list;
		}

		private void ResetCrewRoles()
		{
			uiRoleMenu.RoleSlotHandler.isSlotDraggable = true;
			uiRoleMenu.SetFilterChecker(isShowAllRole: true);
			uiRoleMenu.RefreshMenu(_rule);
		}

		private void ResetTeamSupAddValue()
		{
			for (int i = 0; i < 4 && _teamSlotList[i].UIRole != null; i++)
			{
				RoleData role = _teamSlotList[i].UIRole.Role;
				if (role != null)
				{
					RoleData role2 = _teamSlotList[i + 4].UIRole.Role;
					RoleUtil.CalculateAndSetSupAddValue(role, role2);
				}
			}
		}

		private void UpdateTeamScoreLabel()
		{
			List<RoleData> teamRoleDataList = GetTeamRoleDataList();
			int dummyTeamScore = RoleUtil.GetDummyTeamScore(teamRoleDataList);
			if (_teamScore != null)
			{
				_teamScore.text = $"{dummyTeamScore}";
				_teamScore.color = ((dummyTeamScore < _teamScoreThreshold) ? _TEAM_SCORE_COLOR_RED : _TEAM_SCORE_COLOR_WHITE);
			}
		}

		private void UpdateInfo()
		{
			UpdateTeam();
			UpdateTeamScoreLabel();
			uiRoleMenu.RefreshMenu(_rule, null, refresh: false);
			ActivateConfirmButton();
		}

		private void UpdateTeam()
		{
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < _teamSlotList.Count; i++)
			{
				if (_teamSlotList[i].UIRole != null && _teamSlotList[i].UIRole.Role != null)
				{
					list.Add(_teamSlotList[i].UIRole.Role);
				}
			}
			for (int j = 0; j < _teamSlotList.Count; j++)
			{
				RoleData roledata = ((j >= list.Count) ? null : list[j]);
				UIRoleData uIRoleDataForTeam = _rule.GetUIRoleDataForTeam(roledata, j);
				if (j < 4)
				{
					int num = j + 4;
					RoleData supRoleData = ((num >= list.Count) ? null : list[num]);
					RoleUtil.CalculateAndSetSupAddValue(uIRoleDataForTeam.Role, supRoleData);
				}
				_teamSlotList[j].SetData(uIRoleDataForTeam, j);
			}
			_rule.TeamRoles = list;
		}

		private void SetAddValueOnSwapInTeam(int RoleOrderA, int RoleOrderB)
		{
			if (_teamSlotList[RoleOrderB].UIRole.Role == null)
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
			RoleData role = _teamSlotList[index2].UIRole.Role;
			RoleData role2 = _teamSlotList[index].UIRole.Role;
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
					RoleData role = _teamSlotList[index].UIRole.Role;
					RoleData supRoleData = ((num < 8) ? _teamSlotList[num].UIRole.Role : null);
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
					RoleData role = _teamSlotList[index].UIRole.Role;
					RoleData supRoleData = _teamSlotList[num].UIRole.Role;
					RoleUtil.CalculateAndSetSupAddValue(role, supRoleData);
				}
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
					role = _teamSlotList[index].UIRole.Role;
					if (role == null)
					{
						break;
					}
					if (num2 >= 8)
					{
						RoleUtil.ResetRoleDummySupAddValue(role);
						continue;
					}
					RoleData role2 = _teamSlotList[num2].UIRole.Role;
					RoleUtil.CalculateAndSetSupAddValue(role, role2);
				}
				role = _teamSlotList[RoleOrderA].UIRole.Role;
				RoleUtil.ResetRoleDummySupAddValue(role);
				return;
			}
			num = 8;
			for (int j = RoleOrderA; j < num; j++)
			{
				int index = j - 4;
				int num2 = j + 1;
				RoleData role = _teamSlotList[index].UIRole.Role;
				if (num2 >= 8)
				{
					RoleUtil.ResetRoleDummySupAddValue(role);
					continue;
				}
				RoleData role2 = _teamSlotList[num2].UIRole.Role;
				RoleUtil.CalculateAndSetSupAddValue(role, role2);
			}
		}

		public void SendEditTeamRpc()
		{
			if (_sendingTeamEditRpc)
			{
				return;
			}
			_sendingTeamEditRpc = true;
			OpenLoadingMinor();
			if (IsEndlessTower)
			{
				List<string> list = new List<string>();
				for (int i = 0; i < _teamSlotList.Count; i++)
				{
					if (_teamSlotList[i].UIRole != null && _teamSlotList[i].UIRole.Role != null)
					{
						list.Add(_teamSlotList[i].UIRole.Role.uid);
					}
				}
				SingletonBase<PlayerEndlessTower>.Instance.SendEditTeamReq(list, SingletonBase<PlayerEndlessTower>.Instance.GetTeamDeployments());
				return;
			}
			string[] array = new string[4];
			string[] array2 = new string[4];
			for (int j = 0; j < _teamSlotList.Count; j++)
			{
				if (_teamSlotList[j].UIRole != null && _teamSlotList[j].UIRole.Role != null)
				{
					if (j < 4)
					{
						array[j] = _teamSlotList[j].UIRole.Role.uid;
					}
					else
					{
						array2[j - 4] = _teamSlotList[j].UIRole.Role.uid;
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
				ResetTeamRoles();
				UpdateTeamScoreLabel();
				CloseLoadingMinor();
				BR.GSceneMgr.ShowConfirmMsg(1024, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				if (_teamCompiledAction != null)
				{
					_teamCompiledAction();
				}
				CheckPanelMenuButtonNotify();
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
			for (int i = 0; i < _teamSlotList.Count; i++)
			{
				_teamSlotList[i].Refresh();
			}
		}

		private void AvatarChangingReceived(RoleEvent evt)
		{
			ServerAvatarChangingEventArgs serverAvatarChangingEventArgs = (ServerAvatarChangingEventArgs)evt.EventArgs;
			string roleUID = serverAvatarChangingEventArgs.RoleUID;
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(roleUID);
			for (int i = 0; i < _teamSlotList.Count; i++)
			{
				if (_teamSlotList[i].UIRole.Role != null && _teamSlotList[i].UIRole.Role.uid == roleUID)
				{
					UIRoleData uIRoleDataForTeam = _rule.GetUIRoleDataForTeam(role, i);
					_teamSlotList[i].SetData(uIRoleDataForTeam, i);
					_rule.TeamRoles[i] = role;
					break;
				}
			}
			uiRoleMenu.RefreshMenu(_rule, null, refresh: false);
		}

		private void OnSessionLoggedInEvent(SessionEvent e)
		{
			Reset();
			CloseLoadingMinor();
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

		private void CrewSlotOnPress(UIRoleSlot roleSlot, bool pressed)
		{
			if (pressed || roleSlot == null || roleSlot.UIRole == null || roleSlot.UIRole.Role == null)
			{
				return;
			}
			if (uiRoleMenu.LockStatus)
			{
				uiRoleMenu.ChangeRoleLockStatus(roleSlot);
				return;
			}
			for (int i = 0; i < _teamSlotList.Count; i++)
			{
				if (_teamSlotList[i].UIRole.Role == null)
				{
					if (AddRoleToTeam(_teamSlotList[i], roleSlot))
					{
						SetAddValueOnSwapTeamToCrew(i, roleSlot.UIRole.Role);
						UpdateInfo();
					}
					break;
				}
			}
		}

		private void CrewSlotDrop(UIRoleSlot toSlot, UIRoleSlot fromSlot)
		{
			DragCrewRole(fromSlot, toSlot);
		}

		private void CrewSlotDragEnd(UIRoleSlot crewSlot)
		{
			if (crewSlot.UIRole.Role != null)
			{
				UIRoleSlot dragSlotTip = uiRoleMenu.RoleSlotHandler.dragSlotTip;
				UIRoleSlot component = UICamera.hoveredObject.GetComponent<UIRoleSlot>();
				DragCrewRole(dragSlotTip, component);
			}
		}

		private void DragTeamRole(UIRoleSlot fromSlot, UIRoleSlot toSlot)
		{
			if (fromSlot == null || fromSlot.UIRole == null || fromSlot.UIRole.Role == null)
			{
				return;
			}
			int num = _teamSlotList.IndexOf(fromSlot);
			int num2 = _teamSlotList.IndexOf(toSlot);
			if (toSlot != null && toSlot.UIRole != null && toSlot.UIRole.Role != null)
			{
				if (num2 != -1)
				{
					SetAddValueOnSwapInTeam(num2, num);
					if (!_isSamRowSwap)
					{
						SetAddValueOnSwapInTeam(num, num2);
					}
					SwapRoleInTeam(toSlot, fromSlot);
				}
				else if (SwapRoleFromTeamToCrew(fromSlot, toSlot.UIRole))
				{
					SetAddValueOnSwapTeamToCrew(num2, fromSlot.UIRole.Role);
				}
			}
			else
			{
				SetAddValueOnRemove(num);
				RemoveRoleFromTeam(_teamSlotList[num]);
			}
			UpdateInfo();
		}

		private void DragCrewRole(UIRoleSlot fromSlot, UIRoleSlot toSlot)
		{
			if (fromSlot == null || fromSlot.UIRole == null || fromSlot.UIRole.Role == null)
			{
				return;
			}
			int num = _teamSlotList.IndexOf(toSlot);
			if (num != -1)
			{
				bool flag = false;
				if (toSlot == null || toSlot.UIRole.Role == null || toSlot.UIRole.Role == null)
				{
					AddRoleToTeam(toSlot, fromSlot);
				}
				else
				{
					flag = SwapRoleFromTeamToCrew(toSlot, fromSlot.UIRole);
				}
				if (flag)
				{
					SetAddValueOnSwapTeamToCrew(num, fromSlot.UIRole.Role);
				}
				UpdateInfo();
			}
		}

		private void TeamRoleSlotOnPress(UIRoleSlot roleSlot, bool pressed)
		{
			if (pressed)
			{
				return;
			}
			if (uiRoleMenu.LockStatus)
			{
				uiRoleMenu.ChangeRoleLockStatus(roleSlot);
			}
			else if (!(roleSlot == null) && roleSlot.UIRole != null && roleSlot.UIRole.Role != null)
			{
				int num = _teamSlotList.IndexOf(roleSlot);
				if (num != -1)
				{
					SetAddValueOnRemove(num);
					RemoveRoleFromTeam(_teamSlotList[num]);
					UpdateInfo();
				}
			}
		}

		private void TeamRoleSlotOnLongPress(UIRoleSlot roleSlot)
		{
			ShowInTeamCharInfo(roleSlot);
		}

		private void TeamRoleSlotDragEnd(UIRoleSlot teamSlot)
		{
			if (teamSlot.UIRole.Role != null)
			{
				UIRoleSlot component = UICamera.hoveredObject.GetComponent<UIRoleSlot>();
				DragTeamRole(teamSlot, component);
			}
		}

		private void TeamRoleIconOnDrop(UIRoleSlot toSlot, UIRoleSlot fromSlot)
		{
			DragTeamRole(fromSlot, toSlot);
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
					roleData = _teamSlotList[index].UIRole.Role;
				}
				else
				{
					RoleOrderA = ((_teamSlotList[RoleOrderA].UIRole.Role != null) ? RoleOrderA : teamRoleCount);
					int index2 = RoleOrderA - 4;
					atkRoleData = _teamSlotList[index2].UIRole.Role;
					roleData = crewRoleData;
				}
				RoleUtil.CalculateAndSetSupAddValue(atkRoleData, roleData);
				RoleUtil.ResetRoleDummySupAddValue(roleData);
			}
		}

		private void ChangeRoleLockStatus(UIRoleSlot roleSlot)
		{
			if (!(roleSlot == null) && roleSlot.UIRole != null && roleSlot.UIRole.Role != null)
			{
				roleSlot.UIRole.Role.locked = !roleSlot.UIRole.Role.locked;
				for (int i = 0; i < _teamSlotList.Count; i++)
				{
					_teamSlotList[i].Refresh();
				}
				uiRoleMenu.RefreshMenu(_rule, null, refresh: false);
			}
		}

		private void ShowInTeamCharInfo(UIRoleSlot roleSlot)
		{
			if (roleSlot == null || roleSlot.UIRole == null || roleSlot.UIRole.Role == null)
			{
				return;
			}
			List<RoleData> roleDataList = GetTeamRoleDataList();
			int index = -1;
			for (int i = 0; i < roleDataList.Count; i++)
			{
				if (roleDataList[i] == roleSlot.UIRole.Role)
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

		private void ShowInCrewCharInfo(UIRoleSlot roleSlot)
		{
			if (roleSlot == null || roleSlot.UIRole == null || roleSlot.UIRole.Role == null)
			{
				return;
			}
			List<RoleData> roleDataList = GetCrewRoleDataList();
			int index = -1;
			for (int i = 0; i < roleDataList.Count; i++)
			{
				if (roleDataList[i] == roleSlot.UIRole.Role)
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

		private void SwapRoleInTeam(UIRoleSlot teamRoleSlotA, UIRoleSlot teamRoleSlotB)
		{
			UIRoleData uIRole = teamRoleSlotA.UIRole;
			teamRoleSlotA.SetData(teamRoleSlotB.UIRole);
			teamRoleSlotB.SetData(uIRole);
		}

		private bool AddRoleToTeam(UIRoleSlot teamRoleSlot, UIRoleSlot crewRoleSlot)
		{
			EditTeamRule.OperationStatus addToTeamStatus = _rule.GetAddToTeamStatus(crewRoleSlot.UIRole.Role);
			if (!CheckStatusAndShowMessage(addToTeamStatus))
			{
				return false;
			}
			_newMemberRoleUID = crewRoleSlot.UIRole.Role.uid;
			_swappedRoleUID = null;
			teamRoleSlot.SetData(_rule.GetUIRoleDataForTeam(crewRoleSlot.UIRole.Role));
			CheckHasJob();
			SendCrewToTeamTriggerIDs();
			return true;
		}

		private void RemoveRoleFromTeam(UIRoleSlot teamRoleSlot)
		{
			EditTeamRule.OperationStatus removeFromTeamStatus = _rule.GetRemoveFromTeamStatus(teamRoleSlot.UIRole.Role);
			if (CheckStatusAndShowMessage(removeFromTeamStatus))
			{
				teamRoleSlot.SetData(_rule.GetUIRoleDataForTeam(null));
			}
		}

		private bool SwapRoleFromTeamToCrew(UIRoleSlot teamRoleSlot, UIRoleData crewRoleData)
		{
			EditTeamRule.OperationStatus swapRoleStatus = _rule.GetSwapRoleStatus(teamRoleSlot.UIRole.Role, crewRoleData.Role);
			if (!CheckStatusAndShowMessage(swapRoleStatus))
			{
				return false;
			}
			_newMemberRoleUID = crewRoleData.Role.uid;
			_swappedRoleUID = teamRoleSlot.UIRole.Role.uid;
			teamRoleSlot.SetData(_rule.GetUIRoleDataForTeam(crewRoleData.Role));
			CheckHasJob();
			return true;
		}

		private void ActivateConfirmButton()
		{
			if ((bool)_btnConfirm)
			{
				_btnConfirm.isEnabled = CheckIsChanged() && GetTeamRoleCount() != 0;
			}
		}

		private void TeamCompileButtonOnClick(GameObject go)
		{
			_teamCompiledAction = null;
			SendEditTeamRpc();
		}

		private void OpenCrewOnClick(GameObject go)
		{
			if (_btnOpenCrew != null)
			{
				_btnOpenCrew.gameObject.SetGoActive(bActive: false);
				_btnConfirm.gameObject.SetGoActive(bActive: true);
				Timing.RunCoroutine(RefreshConfirmButtonAfterAFrame());
			}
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

		private void OpenHelperManual(GameObject obj)
		{
			PanelUtil.CheckLaunchPanelBeforeDo("panel_common_manual", PanelAnchor.Center, PanelControlOption.ActivePanel, OnLaunchedHelperManual);
		}

		private void OnLaunchedHelperManual()
		{
			PanelCommonManual panel = BR.GCorePanelMgr.GetPanel<PanelCommonManual>();
			if ((bool)panel)
			{
				panel.SetManualTexts(200002313, 4739);
			}
		}
	}
}
