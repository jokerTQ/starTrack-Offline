using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Event;
using Game.Gui.Component.Role.Rule;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	[RequireComponent(typeof(UIRoleIconMouseHandler))]
	public class UIRoleTeamBar : MonoBehaviour
	{
		[SerializeField]
		private UIRoleIconList _iconList;

		private UIRoleIconMouseHandler _mouseHandler;

		private UIRoleIcon _currentSelect;

		private TeamBarRule _rule;

		private int First => 0;

		private int Last => _iconList.Count - 1;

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

		public EventDispatcher<UIRoleIconEvent> Event => MouseHandler.Event;

		public UIRoleIcon CurrentSelect
		{
			get
			{
				return _currentSelect;
			}
			set
			{
				if ((bool)_currentSelect)
				{
					_rule.Parse(_currentSelect.UIRole);
					_currentSelect.UIRole.Type &= ~UIRoleType.MainSelect;
					_currentSelect.Refresh();
				}
				_currentSelect = value;
				_rule.Parse(_currentSelect.UIRole);
				if (_currentSelect == LastIcon)
				{
					SetLastIconType();
				}
				_currentSelect.UIRole.Type |= UIRoleType.MainSelect;
				_currentSelect.Refresh();
			}
		}

		public UIRoleIcon LastIcon => _iconList.Icons[Last];

		public void Init(TeamBarRule teamBarRule, int teamIndex)
		{
			_rule = teamBarRule;
			InitRoles(SingletonBase<PlayerRole>.Instance.GetTeamRolesList(teamIndex));
		}

		public void RefreshAllIcons()
		{
			SetLastIconType();
			for (int i = 0; i < _iconList.Count; i++)
			{
				_iconList.Icons[i].Refresh();
			}
		}

		public void SetRole(RoleData roleData)
		{
			for (int i = 0; i < _iconList.Count; i++)
			{
				if (_iconList.Icons[i].UIRole.Role == roleData)
				{
					CurrentSelect = _iconList.Icons[i];
					return;
				}
			}
			_iconList.Icons[Last].UIRole.Role = roleData;
			CurrentSelect = _iconList.Icons[Last];
			RefreshAllIcons();
		}

		private void InitRoles(List<RoleData> roles)
		{
			UIRoleData uIRoleData = null;
			for (int i = 0; i < _iconList.Count; i++)
			{
				uIRoleData = ((i >= roles.Count) ? new UIRoleData(null) : new UIRoleData(roles[i]));
				_rule.Parse(uIRoleData);
				if (uIRoleData.Role == null)
				{
					uIRoleData.Type |= (UIRoleType)(_iconList.ShowIconBG ? 1 : 0);
				}
				_iconList.Icons[i].SetData(uIRoleData);
			}
			CurrentSelect = _iconList.Icons[First];
			SetLastIconType();
		}

		private void SetLastIconType()
		{
			_iconList.Icons[Last].UIRole.Type |= UIRoleType.Change;
			_iconList.Icons[Last].Refresh();
		}
	}
}
