using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Event;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.Dropdown;
using Game.Gui.Component.Role;
using Game.Player.Role;
using UnityEngine;

namespace Game.Console.Role
{
	[RequireComponent(typeof(UIRoleIconMouseHandler))]
	public class UIRolesMenu : MonoBehaviour
	{
		[SerializeField]
		private UIDropdown _dropdown;

		[SerializeField]
		private UISortOrder _sortOrder;

		[SerializeField]
		private UICheckBox _filterChecker;

		[SerializeField]
		private UILabel _memberLabel;

		[SerializeField]
		private UIRoleIconList _iconList;

		[SerializeField]
		private UIPageLabel _pageLabel;

		private UIRoleIconMouseHandler _mouseHandler;

		private UIRoleDataMng _manager = new UIRoleDataMng();

		private List<RoleData> Roles;

		private UIRoleIconMouseHandler MouseHandler
		{
			get
			{
				if (!_mouseHandler)
				{
					_mouseHandler = GetComponent<UIRoleIconMouseHandler>();
				}
				return _mouseHandler;
			}
		}

		private int IndexFrom => _iconList.Count * (_pageLabel.Page - 1);

		private int IndexTo => _iconList.Count * _pageLabel.Page;

		private int MaxPage => Mathf.CeilToInt((float)_manager.UIRoleDatas.Count / (float)_iconList.Count);

		public List<UIRoleData> UIRoleDataPool => _manager.UIRoleDataPool;

		public List<UIRoleIcon> UIRoleIcons => _iconList.Icons;

		public EventDispatcher<UIRoleIconEvent> Event => MouseHandler.Event;

		public int Page => _pageLabel.Page;

		public void SetPage(int value)
		{
			_pageLabel.ToPage(value);
		}

		public void UpdateRoleData(UIRoleRule rule)
		{
			if (Roles == null)
			{
				Roles = GetDesignRoles();
			}
			_manager.Init(Roles, rule);
			OnFilterChange();
			UpdateMemberLabel(SingletonBase<PlayerRole>.Instance.RolePool.Count, SingletonBase<PlayerRole>.Instance.MaxNumber);
		}

		public void RefreshIcons()
		{
			int num = 0;
			for (int i = IndexFrom; i < IndexTo; i++)
			{
				if (i < _manager.UIRoleDatas.Count)
				{
					_iconList.Icons[num].SetData(_manager.UIRoleDatas[i]);
				}
				else
				{
					UIRoleData.Empty.Type = (_iconList.ShowIconBG ? UIRoleType.BackGround : UIRoleType.None);
					_iconList.Icons[num].SetData(UIRoleData.Empty);
				}
				num++;
			}
		}

		public UIRoleData GetUIRoleData(RoleData data)
		{
			for (int i = 0; i < UIRoleDataPool.Count; i++)
			{
				if (UIRoleDataPool[i].Role.uid == data.uid)
				{
					return UIRoleDataPool[i];
				}
			}
			return null;
		}

		private void Start()
		{
			_filterChecker.OnValueChange = OnFilterChange;
			_dropdown.OnSelectCb = OnDropdownSelect;
			_sortOrder.OnClickCb = OnOrderChange;
			_pageLabel.OnPageChange = RefreshIcons;
		}

		private void OnEnable()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(12, OnRoleExpand);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(12, OnRoleExpand);
			}
		}

		private List<RoleData> GetDesignRoles()
		{
			List<RoleData> list = new List<RoleData>();
			foreach (R_DesignRoleRow value in RTDesignUtil.RoleForm.Rows.Values)
			{
				if (value.Faction == 0)
				{
					R_DesignLevelRow row = RTDesignUtil.LevelForm.GetRow(value.LevelGroup);
					RoleData gmUIRole = SingletonBase<PlayerRole>.Instance.GetGmUIRole(value.Id, row.LvMin);
					bool usable;
					try
					{
						usable = IsGmUsableRole(gmUIRole);
					}
					catch (Exception ex)
					{
						// one malformed row must not empty the whole dispatch list
						Debug.LogWarning($"GM role {value.Id} skipped: {ex.Message}");
						usable = false;
					}
					if (usable)
					{
						list.Add(gmUIRole);
					}
				}
			}
			return list;
		}

		/// <summary>
		/// The console can only staff a battle character the battle tables and art actually have. The raw
		/// faction-0 rows also contain nonRegular material cards (咪西 etc., used for training/awakening,
		/// not fought with) which have no skills/art by design and must stay listed, plus story-only
		/// stand-ins absent from the battle tables, rows with no craft group/skills, and placeholder
		/// oc/uc/scz models whose half portrait or battle/AT face is missing -- dispatching those
		/// produced characters with no skills, no half portrait, or shadow models in battle.
		/// </summary>
		private static bool IsGmUsableRole(RoleData role)
		{
			if (role == null)
			{
				return false;
			}
			if (role.NonRegular)
			{
				return true;
			}
			if (role.CraftGroup == 0)
			{
				return false;
			}
			// Design rows can name a craft group the craft_learning table has no rows for (80201); the
			// form's GetCraftGroup throws on an unknown group, which aborts the whole list build.
			if (!RTDesignUtil.CraftLearningForm.HasCraftGroup(role.CraftGroup))
			{
				return false;
			}
			List<R_DesignCraftLearningRow> crafts = RTDesignUtil.CraftLearningForm.GetCraftGroup(role.CraftGroup);
			if (crafts == null || crafts.Count == 0 || !role.ShowHalf)
			{
				return false;
			}
			// RoleData.GetAllPossibleCrafts drops rows whose Avatar condition names another costume;
			// a group that leaves nothing for this role's own avatar still shows an empty craft tab.
			bool hasVisibleCraft = false;
			for (int i = 0; i < crafts.Count; i++)
			{
				R_DesignCraftLearningRow craft = crafts[i];
				bool avatarMatches = true;
				for (int j = 0; j < craft.Condition.Length; j++)
				{
					if (craft.Condition[j] == CraftLearningCond.Avatar && craft.Param[j, 0] != role.AvatarId)
					{
						avatarMatches = false;
						break;
					}
				}
				if (avatarMatches)
				{
					hasVisibleCraft = true;
					break;
				}
			}
			if (!hasVisibleCraft)
			{
				return false;
			}
			string battleModel = role.BattleModel ?? string.Empty;
			if (battleModel.StartsWith("oc") || battleModel.StartsWith("uc") || battleModel.StartsWith("scz"))
			{
				return false;
			}
			string portrait = role.Portrait ?? string.Empty;
			if (portrait.StartsWith("oc"))
			{
				return false;
			}
			if (role.BattlePortrait == 0 || role.BattlePortrait == 1060000 ||
				role.BattleFacePortrait == 0 || role.BattleFacePortrait == 1080000)
			{
				return false;
			}
			return true;
		}

		private void OnRoleExpand(RoleEvent e)
		{
			UpdateMemberLabel(SingletonBase<PlayerRole>.Instance.RolePool.Count, SingletonBase<PlayerRole>.Instance.MaxNumber);
		}

		private void UpdateMemberLabel(int current, int max)
		{
			if ((bool)_memberLabel)
			{
				_memberLabel.text = $"{current}/{max}";
			}
		}

		private void OnFilterChange()
		{
			_manager.IsShowAll = _filterChecker.Value;
			_pageLabel.Init(MaxPage);
			Refresh();
		}

		private void OnDropdownSelect(int value)
		{
			Refresh();
		}

		private void OnOrderChange(bool value)
		{
			Refresh();
		}

		private void Refresh()
		{
			_manager.SortData((SortType)_dropdown.ID, _sortOrder.Descending);
			RefreshIcons();
		}
	}
}
