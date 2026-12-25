using System.Collections.Generic;
using Game.Gui.Component.Role;
using MovementEffects;
using UnityEngine;

namespace Game.Console.Role
{
	public class UIRoleConsole : MonoBehaviour
	{
		[SerializeField]
		private UIRolesMenu _menu;

		[SerializeField]
		private UIRoleCreate _creater;

		[SerializeField]
		private UIRoleSearch _searcher;

		private UIRolesMenuRule _rule = new UIRolesMenuRule();

		private bool _firstEnable = true;

		private UIRoleData InitRole
		{
			get
			{
				if (_rule.SelectRole == null)
				{
					return _menu.UIRoleDataPool[0];
				}
				for (int i = 0; i < _menu.UIRoleDataPool.Count; i++)
				{
					if (_menu.UIRoleDataPool[i].Role.id == _rule.SelectRole.Role.id)
					{
						return _menu.UIRoleDataPool[i];
					}
				}
				return _menu.UIRoleDataPool[0];
			}
		}

		private void Start()
		{
			_menu.Event.AddNotExistListener(3, OnSelectRole);
			_creater.OnCreateCb = UpdateMenu;
		}

		private void OnEnable()
		{
			if (_firstEnable)
			{
				Timing.RunCoroutine(FirstEnable());
			}
			else
			{
				UpdateMenu();
			}
		}

		private void OnSelectRole(UIRoleIconEvent e)
		{
			if (!_creater.IsBusy)
			{
				SetSelectRole(e.Icon.UIRole);
			}
		}

		private void SetSelectRole(UIRoleData uiRole)
		{
			_rule.SelectRole = uiRole;
			_menu.RefreshIcons();
			_creater.SetRole(_rule.SelectRole.Role);
		}

		private void UpdateMenu()
		{
			int page = _menu.Page;
			_menu.UpdateRoleData(_rule);
			SetSelectRole(InitRole);
			_menu.SetPage(page);
		}

		private IEnumerator<float> FirstEnable()
		{
			yield return Timing.WaitForOneFrame;
			_firstEnable = false;
			_searcher.Init(_rule, UpdateMenu);
			UpdateMenu();
		}
	}
}
