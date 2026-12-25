using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIRoleList : UIPageViewBase<RoleData>
	{
		public enum QueueMethod
		{
			Not,
			Level,
			Acquire,
			Rarity,
			AddTime
		}

		public enum BlackMethod
		{
			Not,
			Main,
			SelectTraining,
			SelectChar,
			Work,
			Anabasis,
			Compiled,
			MenteeBusy,
			MentorBusy,
			MenteeSelectable,
			MentorSelectable,
			Locked,
			AdvanceRarity,
			Unselectable,
			Unconsumable
		}

		public enum FilterMethod
		{
			Basic,
			Training,
			Advancing,
			Arena
		}

		[SerializeField]
		private UIPlayTween _ptMenuSort;

		[SerializeField]
		private GameObject _gridtRole;

		[SerializeField]
		private UILabel _lbMaxRoleValue;

		[SerializeField]
		private RoleSorting _roleSorting;

		[SerializeField]
		private UISprite _spOrder;

		[SerializeField]
		private UILabel _lbSelectQueue;

		[SerializeField]
		private UILabel _lbLevelQueue;

		[SerializeField]
		private UILabel _lbAcquireQueue;

		[SerializeField]
		private UILabel _lbRarityQueue;

		[SerializeField]
		private UILabel _lbAddTimeQueue;

		public List<UIRoleListUnit> trainingCharRoles;

		public QueueMethod queueMethod = QueueMethod.Level;

		public FilterMethod filterRoleMode;

		private bool _queueForward;

		private int _advancingFilterRarity;

		private Dictionary<RoleData, BlackMethod> _roleBusy = new Dictionary<RoleData, BlackMethod>();

		public List<RoleData> RolesData => datas;

		protected override void OnInit()
		{
			_queueForward = true;
			for (int i = 0; i < base.views.Count; i++)
			{
				trainingCharRoles.Add((UIRoleListUnit)base.views[i]);
				trainingCharRoles[i].TrainingCharList = this;
			}
			base.OnNextPage = ActiveRoleData;
			base.OnPreviousPage = ActiveRoleData;
		}

		private void OnEnable()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(12, RoleExpanded);
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				if (_roleBusy != null)
				{
					_roleBusy.Clear();
					_roleBusy = null;
				}
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(12, RoleExpanded);
			}
		}

		public void SetRolesOnHoveredAction(Action<UIRoleListUnit, bool> action)
		{
			for (int i = 0; i < trainingCharRoles.Count; i++)
			{
				trainingCharRoles[i].DoHover = action;
			}
		}

		public void AddRolesOnHoveredAction(Action<UIRoleListUnit, bool> action)
		{
			for (int i = 0; i < trainingCharRoles.Count; i++)
			{
				UIRoleListUnit uIRoleListUnit = trainingCharRoles[i];
				uIRoleListUnit.DoHover = (Action<UIRoleListUnit, bool>)Delegate.Combine(uIRoleListUnit.DoHover, action);
			}
		}

		public void RemoveRolesOnHoveredAction(Action<UIRoleListUnit, bool> action)
		{
			for (int i = 0; i < trainingCharRoles.Count; i++)
			{
				UIRoleListUnit uIRoleListUnit = trainingCharRoles[i];
				uIRoleListUnit.DoHover = (Action<UIRoleListUnit, bool>)Delegate.Remove(uIRoleListUnit.DoHover, action);
			}
		}

		public void SetRolesOnClickedAction(Action<UIRoleListUnit> action)
		{
			for (int i = 0; i < trainingCharRoles.Count; i++)
			{
				trainingCharRoles[i].DoClick = action;
			}
		}

		public void AddRolesOnClickedAction(Action<UIRoleListUnit> action)
		{
			for (int i = 0; i < trainingCharRoles.Count; i++)
			{
				UIRoleListUnit uIRoleListUnit = trainingCharRoles[i];
				uIRoleListUnit.DoClick = (Action<UIRoleListUnit>)Delegate.Combine(uIRoleListUnit.DoClick, action);
			}
		}

		public void RemoveRolesOnClickedAction(Action<UIRoleListUnit> action)
		{
			for (int i = 0; i < trainingCharRoles.Count; i++)
			{
				UIRoleListUnit uIRoleListUnit = trainingCharRoles[i];
				uIRoleListUnit.DoClick = (Action<UIRoleListUnit>)Delegate.Remove(uIRoleListUnit.DoClick, action);
			}
		}

		public void SetAdvancingFilterRarity(int rarity)
		{
			_advancingFilterRarity = rarity;
			UpdateAttribute();
		}

		public void UpdateRoleData()
		{
			List<RoleData> list = new List<RoleData>();
			using (Dictionary<int, RoleData>.Enumerator enumerator = SingletonBase<PlayerRole>.Instance.RolePool.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.Value.IsOnExpedition(isReal: true))
					{
						list.Add(enumerator.Current.Value);
					}
				}
			}
			_roleSorting.SetAndSort(list, PostUpdating);
		}

		public void InitRoleBusy()
		{
			_roleBusy = new Dictionary<RoleData, BlackMethod>();
		}

		public void SetRoleBusy(RoleData role, BlackMethod method)
		{
			if (role == null)
			{
				return;
			}
			for (int i = 0; i < trainingCharRoles.Count; i++)
			{
				if (trainingCharRoles[i].Role == role)
				{
					trainingCharRoles[i].SetRoleStatusDisplay(method);
				}
			}
			if (_roleBusy.ContainsKey(role))
			{
				_roleBusy[role] = method;
			}
			else
			{
				_roleBusy.Add(role, method);
			}
		}

		public void RoleBusyDeselect(RoleData role)
		{
			for (int i = 0; i < trainingCharRoles.Count; i++)
			{
				if (trainingCharRoles[i].Role == role)
				{
					trainingCharRoles[i].SetRoleStatusDisplay(BlackMethod.Not);
				}
			}
			if (_roleBusy.ContainsKey(role))
			{
				_roleBusy.Remove(role);
			}
		}

		public void SetFilterMethod(FilterMethod method)
		{
			filterRoleMode = method;
			UpdateAttribute();
		}

		public RoleData GetCharListRole(string roleUID)
		{
			for (int i = 0; i < datas.Count; i++)
			{
				if (datas[i].uid == roleUID)
				{
					return datas[i];
				}
			}
			return null;
		}

		private void PostUpdating(SortType sortType)
		{
			SetDatas(_roleSorting.AllRoles);
			SetQueueMethod(sortType);
			SetRolesMode();
			UpdateAttribute();
			UpdateRoleCountLabel();
			RecoverMenuSort();
		}

		private void ActiveRoleData()
		{
			_roleSorting.SetAndSort(datas, PostSorting);
		}

		private void PostSorting(SortType sortType)
		{
			SetQueueMethod(sortType);
			SetRolesMode();
			UpdateDataList();
			UpdateAttribute();
		}

		private void SetQueueMethod(SortType sortType)
		{
			switch (sortType)
			{
			case SortType.Lv:
				queueMethod = QueueMethod.Level;
				break;
			case SortType.Score:
				queueMethod = QueueMethod.Acquire;
				break;
			case SortType.Rarity:
				queueMethod = QueueMethod.Rarity;
				break;
			case SortType.Getting:
				queueMethod = QueueMethod.AddTime;
				break;
			}
		}

		private void UpdateAttribute()
		{
			for (int i = 0; i < trainingCharRoles.Count; i++)
			{
				if (trainingCharRoles[i].Role != null)
				{
					trainingCharRoles[i].SetMode(queueMethod);
					UpdateRoleBlackMethod(trainingCharRoles[i], filterRoleMode);
				}
			}
		}

		private void UpdateRoleBlackMethod(UIRoleListUnit roleData, FilterMethod method)
		{
			switch (method)
			{
			case FilterMethod.Basic:
				roleData.SetRoleStatusDisplay(BlackMethod.Not);
				break;
			case FilterMethod.Training:
				if (roleData.Role.roleType != 0)
				{
					roleData.SetRoleStatusDisplay(BlackMethod.Main);
				}
				else if (roleData.Role.locked)
				{
					roleData.SetRoleStatusDisplay(BlackMethod.Locked);
				}
				else if (roleData.Role.IsInCabin(isReal: true))
				{
					roleData.SetRoleStatusDisplay(BlackMethod.Work);
				}
				else if (roleData.Role.IsInTeam(isReal: true))
				{
					roleData.SetRoleStatusDisplay(BlackMethod.Compiled);
				}
				else if (!roleData.Role.IsConsumable(RoleConsumeContextFlag.ConsumeOnTrain))
				{
					roleData.SetRoleStatusDisplay(BlackMethod.Unconsumable);
				}
				else
				{
					roleData.SetRoleStatusDisplay(BlackMethod.Not);
				}
				break;
			case FilterMethod.Advancing:
				if (roleData.Role.roleType != 0)
				{
					roleData.SetRoleStatusDisplay(BlackMethod.Main);
				}
				else if (roleData.Role.Rarity != _advancingFilterRarity)
				{
					roleData.SetRoleStatusDisplay(BlackMethod.AdvanceRarity);
				}
				else if (roleData.Role.locked)
				{
					roleData.SetRoleStatusDisplay(BlackMethod.Locked);
				}
				else if (roleData.Role.IsInCabin(isReal: true))
				{
					roleData.SetRoleStatusDisplay(BlackMethod.Work);
				}
				else if (roleData.Role.IsInTeam(isReal: true))
				{
					roleData.SetRoleStatusDisplay(BlackMethod.Compiled);
				}
				else if (!roleData.Role.IsConsumable(RoleConsumeContextFlag.ConsumeOnAdvance))
				{
					roleData.SetRoleStatusDisplay(BlackMethod.Unconsumable);
				}
				else
				{
					roleData.SetRoleStatusDisplay(BlackMethod.Not);
				}
				break;
			case FilterMethod.Arena:
				if (roleData.Role.IsNone())
				{
					roleData.SetRoleStatusDisplay(BlackMethod.Not);
				}
				else if (roleData.Role.IsInCabin())
				{
					roleData.SetRoleStatusDisplay(BlackMethod.Work);
				}
				break;
			default:
				Log.Warn("Unknown filter method {0}", method);
				break;
			}
			BlackMethod blackMethod = GetBlackMethod(roleData.Role);
			if (blackMethod != 0)
			{
				roleData.SetRoleStatusDisplay(blackMethod);
			}
		}

		private BlackMethod GetBlackMethod(RoleData role)
		{
			if (_roleBusy.ContainsKey(role))
			{
				return _roleBusy[role];
			}
			return BlackMethod.Not;
		}

		private void SetRolesMode()
		{
			for (int i = 0; i < trainingCharRoles.Count; i++)
			{
				trainingCharRoles[i].SetMode(queueMethod);
			}
		}

		private void UpdateRoleCountLabel()
		{
			if (!(_lbMaxRoleValue == null))
			{
				_lbMaxRoleValue.color = ((datas.Count >= SingletonBase<PlayerRole>.Instance.MaxNumber) ? Color.red : Color.white);
				_lbMaxRoleValue.text = $"{datas.Count}/{SingletonBase<PlayerRole>.Instance.MaxNumber}";
			}
		}

		private void RecoverMenuSort()
		{
			_ptMenuSort.Play(forward: true);
		}

		private void RoleExpanded(RoleEvent evt)
		{
			UpdateRoleCountLabel();
		}
	}
}
