using System;
using System.Collections.Generic;
using Defines;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.Common.Dropdown;
using Game.Gui.Component.Common.Remote;
using Game.Gui.Event;
using Game.Player.Battle;
using Game.Player.Dungeon;
using Game.Player.EndlessTower;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class EditDeployment : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btnSave;

		[SerializeField]
		private EditDeploymentRoleInfo _roleInfo;

		[SerializeField]
		private EditDeploymentRoleIcon _attackRole;

		[SerializeField]
		private EditDeploymentRoleIcon _supportRole;

		[SerializeField]
		private EditDeploymentRoleIcon _deployRole;

		[SerializeField]
		private UIGrid _attackRoleGrid;

		[SerializeField]
		private UIGrid _supportRoleGrid;

		[SerializeField]
		private UIGrid _deployRoleGrid;

		[SerializeField]
		private UIDragDropRoot _uiDragDropRoot;

		[SerializeField]
		private UIRemoteSortIdSeter _teamBarSetter;

		[SerializeField]
		private UIRemoteSortIdSeter _deploymentSetter;

		[SerializeField]
		private UIDropdown _teamSelectDrop;

		private bool _sendingTeamOrderRpc;

		private bool _sendingDeploymentRpc;

		private int _attackRoleCount;

		private int _supportRoleCount;

		private int _deployRoleCount;

		private List<EditDeploymentRoleIcon> _attackRoleIconList;

		private List<EditDeploymentRoleIcon> _supportRoleIconList;

		private List<EditDeploymentRoleIcon> _deployRoleIconList;

		private List<RoleData> _teamMember = new List<RoleData>();

		private List<int> _deploymentIndex = new List<int>();

		private Action _deploymentCompiledAction;

		private bool _isInDungeon;

		private bool _isEndlessTower;

		public int TeamSelect { get; set; }

		public bool IsInDungeon
		{
			get
			{
				return _isInDungeon;
			}
			set
			{
				_teamSelectDrop.gameObject.SetActive(!value);
				_isInDungeon = value;
			}
		}

		public bool IsEndlessTower
		{
			get
			{
				return _isEndlessTower;
			}
			set
			{
				_teamSelectDrop.gameObject.SetActive(!value);
				_isEndlessTower = value;
			}
		}

		private void Start()
		{
			if ((bool)_teamSelectDrop)
			{
				_teamSelectDrop.OnSelectCb = OnTeamSelect;
			}
			UIEventListener.Get(_btnSave.gameObject).onClick = SaveOnClick;
		}

		private void OnEnable()
		{
			TeamSelect = SingletonBase<PlayerRole>.Instance.TeamSelect;
			Reset();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				RemoveAttackRoleIcon();
				RemoveSupportRoleIcon();
				RemoveDeployRoleIcon();
				RemovePlayerEvent();
			}
		}

		public bool CheckIsChanged()
		{
			for (int i = 0; i < _attackRoleIconList.Count; i++)
			{
				RoleData roleData = ((i >= _teamMember.Count) ? null : _teamMember[i]);
				if (!IsSameRole(roleData, _attackRoleIconList[i].Role))
				{
					return true;
				}
				if (roleData == null)
				{
					continue;
				}
				for (int j = 0; j < _deployRoleIconList.Count; j++)
				{
					if (_deployRoleIconList[j].Role != null && IsSameRole(roleData, _deployRoleIconList[j].Role) && i != _deploymentIndex.IndexOf(_deployRoleIconList[j].SlotIndex))
					{
						return true;
					}
				}
			}
			for (int k = 0; k < _supportRoleIconList.Count; k++)
			{
				RoleData roleA = ((k + _attackRoleCount >= _teamMember.Count) ? null : _teamMember[k + _attackRoleCount]);
				if (!IsSameRole(roleA, _supportRoleIconList[k].Role))
				{
					return true;
				}
			}
			return false;
		}

		public void SendDeploymentCompileRpc(Action compiledAction)
		{
			_deploymentCompiledAction = compiledAction;
			SendRoleTeamAndDeploymentRpc();
		}

		public void ResetUI()
		{
			Reset();
		}

		private void SaveOnClick(GameObject go)
		{
			SendDeploymentCompileRpc(null);
		}

		private void SendRoleTeamAndDeploymentRpc()
		{
			if (_sendingTeamOrderRpc || _sendingDeploymentRpc)
			{
				return;
			}
			OpenLoadingMinor();
			if (IsInDungeon)
			{
				if (SendRoleTeamAndDeploymentRpcDungeon())
				{
					_sendingTeamOrderRpc = true;
					_sendingDeploymentRpc = true;
				}
				else
				{
					CloseLoadingMinor();
				}
				return;
			}
			if (IsEndlessTower)
			{
				if (SendRoleTeamAndDeploymentRpcTower())
				{
					_sendingTeamOrderRpc = true;
				}
				else
				{
					CloseLoadingMinor();
				}
				return;
			}
			CheckRoleTeamDataLegal();
			_sendingTeamOrderRpc = true;
			_sendingDeploymentRpc = true;
			SingletonBase<PlayerRole>.Instance.SelectTeam(TeamSelect);
			string[] array = new string[_attackRoleCount];
			string[] array2 = new string[_supportRoleCount];
			for (int i = 0; i < _attackRoleIconList.Count; i++)
			{
				if (_attackRoleIconList[i].Role != null)
				{
					array[i] = _attackRoleIconList[i].Role.uid;
				}
			}
			for (int j = 0; j < _supportRoleIconList.Count; j++)
			{
				if (_supportRoleIconList[j].Role != null)
				{
					array2[j] = _supportRoleIconList[j].Role.uid;
				}
			}
			SingletonBase<PlayerRole>.Instance.SetTeamOrder(array, array2);
			List<uint> list = new List<uint>();
			for (int k = 0; k < _attackRoleIconList.Count; k++)
			{
				if (_attackRoleIconList[k].Role == null)
				{
					continue;
				}
				int num = -1;
				for (int l = 0; l < _deployRoleIconList.Count; l++)
				{
					if (_attackRoleIconList[k].Role == _deployRoleIconList[l].Role)
					{
						num = l;
						break;
					}
				}
				if (num == -1)
				{
					Log.Error("Can not find attack role in deploy icon, deployment compiling failed");
					return;
				}
				int item = num % 7;
				int item2 = num / 7;
				list.Add((uint)item);
				list.Add((uint)item2);
			}
			SingletonBase<PlayerRole>.Instance.Deploy(list);
			_btnSave.isEnabled = false;
		}

		public bool CheckRoleTeamDataLegal()
		{
			bool flag = false;
			List<string> list = new List<string>();
			for (int i = 0; i < _attackRoleIconList.Count; i++)
			{
				if (_attackRoleIconList[i].Role != null)
				{
					string uid = _attackRoleIconList[i].Role.uid;
					if (list.Contains(uid))
					{
						_attackRoleIconList[i].SetRole(null);
						flag = true;
					}
					else
					{
						list.Add(uid);
					}
				}
			}
			for (int j = 0; j < _supportRoleIconList.Count; j++)
			{
				if (_supportRoleIconList[j].Role != null)
				{
					string uid2 = _supportRoleIconList[j].Role.uid;
					if (list.Contains(uid2))
					{
						_supportRoleIconList[j].SetRole(null);
						flag = true;
					}
					else
					{
						list.Add(uid2);
					}
				}
			}
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			List<int> list4 = new List<int>();
			list4.AddRange(PubConsts.C_DEPLOYMENT_POSITION);
			for (int k = 0; k < _attackRoleIconList.Count; k++)
			{
				if (_attackRoleIconList[k].Role == null)
				{
					continue;
				}
				int num = -1;
				for (int l = 0; l < _deployRoleIconList.Count; l++)
				{
					if (_attackRoleIconList[k].Role == _deployRoleIconList[l].Role)
					{
						num = l;
						break;
					}
				}
				if (list2.Contains(num))
				{
					num = -1;
				}
				if (num == -1)
				{
					list3.Add(k);
					flag = true;
					continue;
				}
				list2.Add(num);
				if (list4.Contains(num))
				{
					list4.Remove(num);
				}
			}
			for (int m = 0; m < list3.Count; m++)
			{
				RoleData role = _attackRoleIconList[list3[m]].Role;
				if (list4.Count > 0)
				{
					_deployRoleIconList[list4[0]].SetRole(role);
					list4.RemoveAt(0);
					continue;
				}
				for (int n = 0; n < _deployRoleIconList.Count; n++)
				{
					if (_deployRoleIconList[n].Role == null)
					{
						_deployRoleIconList[n].SetRole(role);
						break;
					}
				}
			}
			return !flag;
		}

		private bool SendRoleTeamAndDeploymentRpcDungeon()
		{
			List<int> list = new List<int>();
			List<string> list2 = new List<string>();
			List<RoleData>[] teamRoles = SingletonBase<PlayerBattle>.Instance.TeamRoles;
			if (teamRoles[0] == null)
			{
				return false;
			}
			for (int i = 0; i < teamRoles[0].Count; i++)
			{
				if (teamRoles[0][i] != null)
				{
					list2.Add(teamRoles[0][i].uid);
				}
			}
			for (int j = 0; j < _attackRoleIconList.Count; j++)
			{
				if (_attackRoleIconList[j].Role == null)
				{
					continue;
				}
				bool flag = false;
				for (int k = 0; k < list2.Count; k++)
				{
					if (_attackRoleIconList[j].Role.uid.Equals(list2[k]))
					{
						flag = true;
						list.Add(k);
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
				for (int l = 0; l < list.Count - 1; l++)
				{
					if (list[l] == list[list.Count - 1])
					{
						return false;
					}
				}
			}
			if (teamRoles[1] != null)
			{
				for (int m = 0; m < teamRoles[1].Count; m++)
				{
					if (teamRoles[1][m] != null)
					{
						list.Add(m + 4);
					}
				}
			}
			List<uint> list3 = new List<uint>();
			for (int n = 0; n < _attackRoleIconList.Count; n++)
			{
				if (_attackRoleIconList[n].Role == null)
				{
					continue;
				}
				int num = -1;
				for (int num2 = 0; num2 < _deployRoleIconList.Count; num2++)
				{
					if (_attackRoleIconList[n].Role == _deployRoleIconList[num2].Role)
					{
						num = num2;
						break;
					}
				}
				if (num == -1)
				{
					Log.Error("Can not find attack role in deploy icon, deployment compiling failed");
					return false;
				}
				int item = num % 7;
				int item2 = num / 7;
				list3.Add((uint)item);
				list3.Add((uint)item2);
			}
			SingletonBase<PlayerRole>.Instance.Deploy(list3);
			_btnSave.isEnabled = false;
			SingletonBase<PlayerDungeon>.Instance.TeamOrderModify(list);
			return true;
		}

		private bool SendRoleTeamAndDeploymentRpcTower()
		{
			List<RoleData>[] teamRolesSeparate = SingletonBase<PlayerEndlessTower>.Instance.GetTeamRolesSeparate();
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			if (teamRolesSeparate[0] == null)
			{
				return false;
			}
			for (int i = 0; i < teamRolesSeparate[0].Count; i++)
			{
				if (teamRolesSeparate[0][i] != null)
				{
					list.Add(teamRolesSeparate[0][i].uid);
				}
			}
			if (teamRolesSeparate[1] != null)
			{
				for (int j = 0; j < teamRolesSeparate[1].Count; j++)
				{
					if (teamRolesSeparate[1][j] != null)
					{
						list.Add(teamRolesSeparate[1][j].uid);
					}
				}
			}
			for (int k = 0; k < _attackRoleIconList.Count; k++)
			{
				if (_attackRoleIconList[k].Role != null)
				{
					list2.Add(_attackRoleIconList[k].Role.uid);
				}
			}
			for (int l = 0; l < _supportRoleIconList.Count; l++)
			{
				if (_supportRoleIconList[l].Role != null)
				{
					list2.Add(_supportRoleIconList[l].Role.uid);
				}
			}
			for (int m = 0; m < list2.Count; m++)
			{
				bool flag = false;
				for (int n = 0; n < list.Count; n++)
				{
					if (list2[m].Equals(list[n]))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			List<int> list3 = new List<int>();
			for (int num = 0; num < _attackRoleIconList.Count; num++)
			{
				if (_attackRoleIconList[num].Role == null)
				{
					continue;
				}
				int num2 = -1;
				for (int num3 = 0; num3 < _deployRoleIconList.Count; num3++)
				{
					if (_deployRoleIconList[num3].Role != null && _attackRoleIconList[num].Role.uid.Equals(_deployRoleIconList[num3].Role.uid))
					{
						num2 = num3;
						break;
					}
				}
				if (num2 == -1)
				{
					Log.Error("Can not find attack role in deploy icon, deployment compiling failed");
					return false;
				}
				int item = num2 % 7;
				int item2 = num2 / 7;
				list3.Add(item);
				list3.Add(item2);
			}
			_btnSave.isEnabled = false;
			SingletonBase<PlayerEndlessTower>.Instance.SendEditTeamReq(list2, list3);
			return true;
		}

		private void EditTeamReceived(RoleEvent evt)
		{
			if (_sendingTeamOrderRpc)
			{
				_sendingTeamOrderRpc = false;
				CheckRpcReceived();
			}
		}

		private void EditTeamReceivedDungeon(PlayerDungeonEvent obj)
		{
			EditTeamReceived(null);
		}

		private void TeamDeploymentReceived(RoleEvent evt)
		{
			if (_sendingDeploymentRpc)
			{
				_sendingDeploymentRpc = false;
				CheckRpcReceived();
			}
		}

		private void CheckRpcReceived()
		{
			if (!_sendingTeamOrderRpc && !_sendingDeploymentRpc)
			{
				CloseLoadingMinor();
				if (_deploymentCompiledAction != null)
				{
					RemovePlayerEvent();
					_deploymentCompiledAction();
				}
				BR.GSceneMgr.ShowConfirmMsg(1024, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				_teamMember = GetTeamMember();
				_deploymentIndex = GetRoleDeploymentIndex();
				Reset();
			}
		}

		private void Reset()
		{
			_sendingTeamOrderRpc = false;
			_sendingDeploymentRpc = false;
			_attackRoleCount = 4;
			_supportRoleCount = 4;
			_deployRoleCount = 42;
			_teamMember = GetTeamMember();
			_deploymentIndex = GetRoleDeploymentIndex();
			if ((bool)_teamSelectDrop)
			{
				_teamSelectDrop.ID = TeamSelect;
			}
			AddPlayerEvent();
			ResetAttackRoleIcon();
			ResetSupportRoleIcon();
			ResetDeployRoleIcon();
			UpdateRemoteSortID();
			ActivateSaveButton();
			_roleInfo.SetRole(null);
		}

		private void ResetAttackRoleIcon()
		{
			RemoveAttackRoleIcon();
			for (int i = 0; i < _attackRoleCount; i++)
			{
				GameObject gameObject = _attackRoleGrid.gameObject.AddChild(_attackRole.gameObject);
				gameObject.SetGoActive(bActive: true);
				int num = i;
				RoleData role = ((num >= _teamMember.Count) ? null : _teamMember[num]);
				EditDeploymentRoleIcon component = gameObject.GetComponent<EditDeploymentRoleIcon>();
				if (component != null)
				{
					component.SetIconType(EditDeploymentRoleIcon.IconType.Attack);
					component.SetRole(role);
					component.SetRoleIconOnHoverAction(RoleIconOnHoverAction);
					component.SetSlotIndex(i);
					_attackRoleIconList.Add(component);
				}
				else
				{
					Log.Error("Can not find component 'EditDeploymentRoleIcon' in attack role icon object(index = {0})", i);
				}
				UIMoveItem component2 = gameObject.GetComponent<UIMoveItem>();
				if (component2 != null)
				{
					component2.Event.AddNotExistListener(MoveItemEvent.ITEM_ON_DROP, ItemDropped);
					continue;
				}
				Log.Error("Can not find component 'UIMoveItem' in attack role icon object(index = {0})", i);
			}
			_attackRoleGrid.Reposition();
		}

		private void RemoveAttackRoleIcon()
		{
			if (_attackRoleIconList != null)
			{
				for (int i = 0; i < _attackRoleIconList.Count; i++)
				{
					UIMoveItem component = _attackRoleIconList[i].GetComponent<UIMoveItem>();
					if (component != null)
					{
						component.Event.RemoveExistListener(MoveItemEvent.ITEM_ON_DROP, ItemDropped);
					}
					_attackRoleIconList[i].gameObject.SetGoActive(bActive: false);
					UnityEngine.Object.Destroy(_attackRoleIconList[i].gameObject);
				}
			}
			_attackRoleIconList = new List<EditDeploymentRoleIcon>();
		}

		private void ResetSupportRoleIcon()
		{
			RemoveSupportRoleIcon();
			for (int i = 0; i < _supportRoleCount; i++)
			{
				GameObject gameObject = _supportRoleGrid.gameObject.AddChild(_supportRole.gameObject);
				gameObject.SetGoActive(bActive: true);
				int num = i + _attackRoleCount;
				RoleData role = ((num >= _teamMember.Count) ? null : _teamMember[num]);
				EditDeploymentRoleIcon component = gameObject.GetComponent<EditDeploymentRoleIcon>();
				if (component != null)
				{
					component.SetIconType(EditDeploymentRoleIcon.IconType.Support);
					component.SetRole(role);
					component.SetRoleIconOnHoverAction(RoleIconOnHoverAction);
					component.SetSlotIndex(i);
					_supportRoleIconList.Add(component);
				}
				else
				{
					Log.Error("Can not find component 'EditDeploymentRoleIcon' in support role icon object(index = {0})", i);
				}
				UIMoveItem component2 = gameObject.GetComponent<UIMoveItem>();
				if (component2 != null)
				{
					component2.Event.AddNotExistListener(MoveItemEvent.ITEM_ON_DROP, ItemDropped);
					continue;
				}
				Log.Error("Can not find component 'UIMoveItem' in support role icon object(index = {0})", i);
			}
			_supportRoleGrid.Reposition();
		}

		private void RemoveSupportRoleIcon()
		{
			if (_supportRoleIconList != null)
			{
				for (int i = 0; i < _supportRoleIconList.Count; i++)
				{
					UIMoveItem component = _supportRoleIconList[i].GetComponent<UIMoveItem>();
					if (component != null)
					{
						component.Event.RemoveExistListener(MoveItemEvent.ITEM_ON_DROP, ItemDropped);
					}
					_supportRoleIconList[i].gameObject.SetGoActive(bActive: false);
					UnityEngine.Object.Destroy(_supportRoleIconList[i].gameObject);
				}
			}
			_supportRoleIconList = new List<EditDeploymentRoleIcon>();
		}

		private void ResetDeployRoleIcon()
		{
			RemoveDeployRoleIcon();
			for (int i = 0; i < _deployRoleCount; i++)
			{
				GameObject gameObject = _deployRoleGrid.gameObject.AddChild(_deployRole.gameObject);
				gameObject.SetGoActive(bActive: true);
				RoleData role = null;
				int num = _deploymentIndex.IndexOf(i);
				if (num != -1 && num < _teamMember.Count)
				{
					role = _teamMember[num];
				}
				EditDeploymentRoleIcon component = gameObject.GetComponent<EditDeploymentRoleIcon>();
				if (component != null)
				{
					component.SetIconType(EditDeploymentRoleIcon.IconType.Deploy);
					component.SetRole(role);
					component.SetRoleIconOnHoverAction(RoleIconOnHoverAction);
					component.SetSlotIndex(i);
					_deployRoleIconList.Add(component);
				}
				else
				{
					Log.Error("Can not find component 'EditDeploymentRoleIcon' in deploy role icon object(index = {0})", i);
				}
				UIMoveItem component2 = gameObject.GetComponent<UIMoveItem>();
				if (component2 != null)
				{
					component2.Event.AddNotExistListener(MoveItemEvent.ITEM_ON_DROP, ItemDropped);
					continue;
				}
				Log.Error("Can not find component 'UIMoveItem' in deploy role icon object(index = {0})", i);
			}
			_deployRoleGrid.Reposition();
		}

		private void RemoveDeployRoleIcon()
		{
			if (_deployRoleIconList != null)
			{
				for (int i = 0; i < _deployRoleIconList.Count; i++)
				{
					UIMoveItem component = _deployRoleIconList[i].GetComponent<UIMoveItem>();
					if (component != null)
					{
						component.Event.RemoveExistListener(MoveItemEvent.ITEM_ON_DROP, ItemDropped);
					}
					_deployRoleIconList[i].gameObject.SetGoActive(bActive: false);
					UnityEngine.Object.Destroy(_deployRoleIconList[i].gameObject);
				}
			}
			_deployRoleIconList = new List<EditDeploymentRoleIcon>();
		}

		private void UpdateRemoteSortID()
		{
		}

		private void ItemDropped(MoveItemEvent evt)
		{
			if (evt.source == null || evt.dropSurface == null)
			{
				return;
			}
			EditDeploymentRoleIcon component = evt.source.GetComponent<EditDeploymentRoleIcon>();
			if (component == null)
			{
				Log.Warn("Can not find component 'EditDeploymentRoleIcon' in source gameobject");
				return;
			}
			EditDeploymentRoleIcon component2 = evt.dropSurface.GetComponent<EditDeploymentRoleIcon>();
			if (component2 == null)
			{
				Log.Warn("Can not find component 'EditDeploymentRoleIcon' in dropSurface gameobject");
			}
			else if (component.Type == EditDeploymentRoleIcon.IconType.Attack && component2.Type == EditDeploymentRoleIcon.IconType.Attack)
			{
				SwapAttacker(component, component2);
			}
			else if (!IsInDungeon && component.Type == EditDeploymentRoleIcon.IconType.Attack && component2.Type == EditDeploymentRoleIcon.IconType.Support)
			{
				SwapAttackerToSupporter(component, component2);
			}
			else if (!IsInDungeon && component.Type == EditDeploymentRoleIcon.IconType.Support && component2.Type == EditDeploymentRoleIcon.IconType.Attack)
			{
				SwapAttackerToSupporter(component2, component);
			}
			else if (!IsInDungeon && component.Type == EditDeploymentRoleIcon.IconType.Support && component2.Type == EditDeploymentRoleIcon.IconType.Support)
			{
				SwapSupporter(component, component2);
			}
			else if (component.Type == EditDeploymentRoleIcon.IconType.Deploy && component2.Type == EditDeploymentRoleIcon.IconType.Deploy)
			{
				ChangeDeployPosition(component, component2);
			}
		}

		private void SwapAttacker(EditDeploymentRoleIcon attackerA, EditDeploymentRoleIcon attackerB)
		{
			if (attackerA.Role != null && attackerB.Role != null && !(attackerA == attackerB))
			{
				SwapRole(attackerA, attackerB);
				ActivateSaveButton();
			}
		}

		private void SwapSupporter(EditDeploymentRoleIcon supporterA, EditDeploymentRoleIcon supporterB)
		{
			if (supporterA.Role != null && supporterB.Role != null && !(supporterA == supporterB))
			{
				SwapRole(supporterA, supporterB);
				ActivateSaveButton();
			}
		}

		private void SwapAttackerToSupporter(EditDeploymentRoleIcon attacker, EditDeploymentRoleIcon supporter)
		{
			if (attacker.Role == null || supporter.Role == null)
			{
				return;
			}
			int num = -1;
			for (int i = 0; i < _deployRoleIconList.Count; i++)
			{
				if (_deployRoleIconList[i].Role == attacker.Role)
				{
					_deployRoleIconList[i].SetRole(supporter.Role);
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				Log.Warn("Attack role is not exist in deployed list");
				return;
			}
			SwapRole(attacker, supporter);
			ActivateSaveButton();
		}

		private void ChangeDeployPosition(EditDeploymentRoleIcon oldPos, EditDeploymentRoleIcon newPos)
		{
			if (oldPos.Role != null && !(oldPos == newPos))
			{
				SwapRole(oldPos, newPos);
				ActivateSaveButton();
			}
		}

		private void SwapRole(EditDeploymentRoleIcon iconA, EditDeploymentRoleIcon iconB)
		{
			RoleData role = iconA.Role;
			iconA.SetRole(iconB.Role);
			iconB.SetRole(role);
		}

		private void ActivateSaveButton()
		{
			_btnSave.isEnabled = CheckIsChanged();
		}

		private List<RoleData> GetTeamMember()
		{
			List<RoleData> list = new List<RoleData>();
			List<RoleData>[] array = null;
			array = (IsInDungeon ? SingletonBase<PlayerBattle>.Instance.TeamRoles : ((!IsEndlessTower) ? SingletonBase<PlayerRole>.Instance.GetTeamRoles(TeamSelect) : SingletonBase<PlayerEndlessTower>.Instance.GetTeamRolesSeparate()));
			for (int i = 0; i < array.Length; i++)
			{
				for (int j = 0; j < array[i].Count; j++)
				{
					list.Add(array[i][j]);
				}
			}
			return list;
		}

		private List<int> GetRoleDeploymentIndex()
		{
			List<int> list = null;
			list = ((!IsEndlessTower) ? SingletonBase<PlayerRole>.Instance.GetDeployment(TeamSelect) : SingletonBase<PlayerEndlessTower>.Instance.GetTeamDeployments());
			List<int> list2 = new List<int>();
			for (int i = 0; i < _attackRoleCount; i++)
			{
				int num = list[i * 2];
				int num2 = list[i * 2 + 1];
				int item = num2 * 7 + num;
				list2.Add(item);
			}
			return list2;
		}

		private bool IsSameRole(RoleData roleA, RoleData roleB)
		{
			if (roleA == null && roleB == null)
			{
				return true;
			}
			if (roleA != null && roleB != null && roleA.uid == roleB.uid)
			{
				return true;
			}
			return false;
		}

		private void RoleIconOnHoverAction(EditDeploymentRoleIcon roleIcon, bool hoverState)
		{
			_roleInfo.SetRole((!hoverState) ? null : roleIcon.Role);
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
			SendRoleTeamAndDeploymentRpc();
			ParamUnitSettingOption<int> paramUnitSettingOption = UnitSettingOption.FindOption(param, "int_param") as ParamUnitSettingOption<int>;
			TeamSelect = paramUnitSettingOption.paramLists[0];
		}

		private void Cancel(UnitSettingOption[] param)
		{
			ParamUnitSettingOption<int> paramUnitSettingOption = UnitSettingOption.FindOption(param, "int_param") as ParamUnitSettingOption<int>;
			TeamSelect = paramUnitSettingOption.paramLists[0];
			Reset();
		}

		private void AddPlayerEvent()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(4, EditTeamReceived);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(14, TeamDeploymentReceived);
			if (IsInDungeon)
			{
				PlayerDungeon.AddListener(39, EditTeamReceivedDungeon);
			}
		}

		private void RemovePlayerEvent()
		{
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(4, EditTeamReceived);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(14, TeamDeploymentReceived);
			if (IsInDungeon)
			{
				PlayerDungeon.RemoveListener(39, EditTeamReceivedDungeon);
			}
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("EditDeployment");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("EditDeployment");
		}
	}
}
