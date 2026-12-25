using Game.Core.Common;
using Game.Core.Event;
using Game.Gui.Component.Common.Dropdown;
using Game.Gui.Component.Role.Rule;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleTeamMenu : MonoBehaviour
	{
		[SerializeField]
		private UIRoleTeamBar _bar;

		[SerializeField]
		private UIRoleIconMenu _iconMenu;

		[SerializeField]
		private UIButton _cancelBtn;

		[SerializeField]
		private UIButton _bgCancelBtn;

		[SerializeField]
		private UIButton _changeBtn;

		[SerializeField]
		private UIDropdown _teamSelectDrop;

		[SerializeField]
		private UIPlayTween _iconMenuPlayIn;

		[SerializeField]
		private UIPlayTween _iconMenuPlayOut;

		[SerializeField]
		private bool _isUpdateRole;

		private EventDispatcher<UIRoleTeamMenuEvent> _event;

		private TeamBarRule _barRule;

		private TeamMenuRule _rule;

		private int _teamSelect;

		public RoleData CurrentRole
		{
			get
			{
				return _bar.CurrentSelect.UIRole.Role;
			}
			set
			{
				_bar.SetRole(value);
			}
		}

		public RoleData LastRole => _bar.LastIcon.UIRole.Role;

		public bool IsBarLastRole => _bar.CurrentSelect == _bar.LastIcon;

		public EventDispatcher<UIRoleTeamMenuEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<UIRoleTeamMenuEvent>();
				}
				return _event;
			}
		}

		public bool IsUpdateRole
		{
			get
			{
				return _isUpdateRole;
			}
			set
			{
				_isUpdateRole = value;
			}
		}

		public void SetRule(TeamMenuRule rule, TeamBarRule barRule = null)
		{
			_teamSelect = SingletonBase<PlayerRole>.Instance.TeamSelect;
			if ((bool)_teamSelectDrop)
			{
				_teamSelectDrop.ID = _teamSelect;
			}
			_rule = rule;
			_rule.TeamRoles = SingletonBase<PlayerRole>.Instance.GetTeamRolesList(_teamSelect);
			_barRule = ((barRule == null) ? new TeamBarRule() : barRule);
			_rule.Init(ShowIconMenu, BarIconClick, MenuIconClick);
			_bar.Init(_barRule, _teamSelect);
			UIRoleChange componentInChildren = _bar.LastIcon.GetComponentInChildren<UIRoleChange>();
			if (componentInChildren != null)
			{
				componentInChildren.OnClickCb = _rule.CheckShowMenu;
			}
		}

		public void RemoveBarLastRole()
		{
			_rule.SelectRole = null;
			_bar.LastIcon.SetData(new UIRoleData(null));
			_bar.RefreshAllIcons();
		}

		private void Awake()
		{
			if ((bool)_teamSelectDrop)
			{
				_teamSelectDrop.OnSelectCb = OnTeamSelect;
			}
		}

		private void OnEnable()
		{
			_bar.Event.AddNotExistListener(3, OnBarIconClick);
			_bar.Event.AddNotExistListener(1, OnIconHoverIn);
			_bar.Event.AddNotExistListener(2, OnIconHoverOut);
			if ((bool)_changeBtn)
			{
				EventDelegate.Add(_changeBtn.onClick, OnChangeRoleClick);
			}
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(2, OnRoleUpdated);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				_bar.Event.ClearListeners();
				if ((bool)_changeBtn)
				{
					EventDelegate.Remove(_changeBtn.onClick, OnChangeRoleClick);
				}
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(2, OnRoleUpdated);
			}
		}

		private void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void ShowIconMenu()
		{
			Event.Dispatch(1, UIRoleTeamMenuEvent.Empty);
			_iconMenu.Event.AddNotExistListener(3, OnMenuIconClick);
			_iconMenu.Event.AddNotExistListener(1, OnIconHoverIn);
			_iconMenu.Event.AddNotExistListener(2, OnIconHoverOut);
			_bgCancelBtn.gameObject.SetGoActive(bActive: true);
			EventDelegate.Add(_cancelBtn.onClick, HideIconMenu);
			EventDelegate.Add(_bgCancelBtn.onClick, HideIconMenu);
			_iconMenu.UpdateRoleData(_rule);
			if (_rule.SelectRole != null)
			{
				_rule.SelectRole = _iconMenu.GetUIRoleData(_rule.SelectRole.Role);
				_iconMenu.RefreshIcons();
			}
			_iconMenuPlayIn.Play(forward: true);
		}

		private void HideIconMenu()
		{
			_iconMenu.Event.ClearListeners();
			_bgCancelBtn.gameObject.SetGoActive(bActive: false);
			EventDelegate.Remove(_cancelBtn.onClick, HideIconMenu);
			EventDelegate.Remove(_bgCancelBtn.onClick, HideIconMenu);
			_iconMenuPlayOut.Play(forward: true);
			Event.Dispatch(2, UIRoleTeamMenuEvent.Empty);
		}

		private void OnBarIconClick(UIRoleIconEvent e)
		{
			if (e.Icon == _bar.LastIcon && e.Icon.UIRole.Role == null)
			{
				_rule.CheckShowMenu();
			}
			if (e.Icon.UIRole.Role != null && CurrentRole != e.Icon.UIRole.Role)
			{
				_rule.BarIconSelect(e.Icon);
			}
		}

		private void BarIconClick(UIRoleIcon icon)
		{
			_bar.CurrentSelect = icon;
			Event.Dispatch(3, UIRoleTeamMenuEvent.Empty);
		}

		protected bool CheckInTeam(RoleData role)
		{
			for (int i = 0; i < _rule.TeamRoles.Count; i++)
			{
				if (_rule.TeamRoles[i].uid == role.uid)
				{
					return true;
				}
			}
			return false;
		}

		private void OnMenuIconClick(UIRoleIconEvent e)
		{
			if (e.Icon.UIRole != null && e.Icon.UIRole.Role != null && !CheckInTeam(e.Icon.UIRole.Role) && CurrentRole != e.Icon.UIRole.Role)
			{
				_rule.MenuIconSelect(e.Icon);
			}
		}

		private void OnChangeRoleClick()
		{
			ShowIconMenu();
		}

		private void MenuIconClick(UIRoleIcon icon)
		{
			_rule.SelectRole = icon.UIRole;
			_iconMenu.RefreshIcons();
			_bar.LastIcon.SetData(new UIRoleData(icon.UIRole.Role));
			_bar.CurrentSelect = _bar.LastIcon;
			Event.Dispatch(3, UIRoleTeamMenuEvent.Empty);
		}

		private void OnIconHoverIn(UIRoleIconEvent e)
		{
			if (e.Icon.UIRole.Role != null && !e.Icon.UIRole.IsFiltered)
			{
				Event.Dispatch(4, new UIRoleTeamMenuEvent(e.Icon.UIRole.Role));
			}
		}

		private void OnIconHoverOut(UIRoleIconEvent e)
		{
			if (e.Icon.UIRole.Role != null && !e.Icon.UIRole.IsFiltered)
			{
				Event.Dispatch(5, new UIRoleTeamMenuEvent(e.Icon.UIRole.Role));
			}
		}

		private void OnRoleUpdated(RoleEvent e)
		{
			if (IsUpdateRole)
			{
				UIRoleIcon currentSelect = _bar.CurrentSelect;
				RoleData lastRole = LastRole;
				_bar.Init(_barRule, _teamSelect);
				if (lastRole != null)
				{
					lastRole = SingletonBase<PlayerRole>.Instance.GetRole(lastRole.uid);
					_bar.LastIcon.SetData(new UIRoleData(lastRole));
				}
				_bar.CurrentSelect = currentSelect;
				Event.Dispatch(6, UIRoleTeamMenuEvent.Empty);
			}
		}

		private void OnTeamSelect(int teamIndex)
		{
			_teamSelect = teamIndex;
			_rule.TeamRoles = SingletonBase<PlayerRole>.Instance.GetTeamRolesList(_teamSelect);
			_rule.SelectRole = null;
			_bar.Init(_barRule, _teamSelect);
			Event.Dispatch(3, UIRoleTeamMenuEvent.Empty);
		}
	}
}
