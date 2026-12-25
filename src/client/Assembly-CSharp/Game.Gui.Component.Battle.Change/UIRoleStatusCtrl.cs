using System.Collections.Generic;
using Game.Battle;
using Game.Gui.Component.Common.UIStatus;
using Game.Player.Role;
using Game.Player.Status;
using UnityEngine;

namespace Game.Gui.Component.Battle.Change
{
	public class UIRoleStatusCtrl : MonoBehaviour
	{
		private List<UIStatusIcon> _icons = new List<UIStatusIcon>();

		[SerializeField]
		private UIStatusIcon _pref;

		[SerializeField]
		private int _max = 6;

		private UITable _uiTable;

		private RoleData _role;

		private GameObject Prefab => _pref.gameObject;

		private UITable UITable
		{
			get
			{
				if (!_uiTable)
				{
					_uiTable = GetComponent<UITable>();
				}
				return _uiTable;
			}
		}

		public void SetRole(RoleData role)
		{
			_role = role;
			UpdateIcons();
		}

		private void UpdateIcons()
		{
			ClearIcons();
			List<Status> limitStatuses = BattleUtil.GetLimitStatuses(_role.uid, _max);
			for (int i = 0; i < limitStatuses.Count; i++)
			{
				AddIcon(limitStatuses[i]);
			}
			SortIcon();
		}

		private void ClearIcons()
		{
			for (int i = 0; i < _icons.Count; i++)
			{
				Object.Destroy(_icons[i].gameObject);
			}
			_icons.Clear();
		}

		private void AddIcon(Status status)
		{
			if (status.HasIcon())
			{
				GameObject gameObject = (GameObject)Object.Instantiate(Prefab);
				gameObject.transform.SetParent(base.transform, worldPositionStays: false);
				UIStatusIcon component = gameObject.GetComponent<UIStatusIcon>();
				component.SetStatus(status);
				_icons.Add(component);
			}
		}

		private void SortIcon()
		{
			_icons.Sort(SortByIconId);
			for (int i = 0; i < _icons.Count; i++)
			{
				_icons[i].name = i.ToString();
			}
			UITable.repositionNow = true;
		}

		private static int SortByIconId(UIStatusIcon a, UIStatusIcon b)
		{
			if (a.IconId > b.IconId)
			{
				return 1;
			}
			if (a.IconId < b.IconId)
			{
				return -1;
			}
			return 0;
		}
	}
}
