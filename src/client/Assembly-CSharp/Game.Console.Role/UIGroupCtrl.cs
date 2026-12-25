using System.Collections.Generic;
using Game.Design;
using Game.Gui.Component.AP;
using UnityEngine;

namespace Game.Console.Role
{
	public class UIGroupCtrl : MonoBehaviour
	{
		[SerializeField]
		private UIIntInput _input;

		[SerializeField]
		private UIPlayTween _tween;

		private List<int> _groupIds;

		private int _currentValue;

		private List<int> GroupIds
		{
			get
			{
				if (_groupIds == null)
				{
					_groupIds = RTDesignUtil.RoleForm.GroupIds;
				}
				return _groupIds;
			}
		}

		public int CurrentValue
		{
			get
			{
				return _currentValue;
			}
			set
			{
				_input.Value = value;
				_currentValue = value;
			}
		}

		public void Init()
		{
			_input.OnSubmit = OnSubmit;
			CurrentValue = GroupIds[0];
		}

		public void Next()
		{
			SetValueToIndex(GroupIds.IndexOf(CurrentValue) + 1);
		}

		public void Previous()
		{
			SetValueToIndex(GroupIds.IndexOf(CurrentValue) - 1);
		}

		private void OnSubmit()
		{
			if (RTDesignUtil.RoleForm.ContainsGroupID(_input.Value))
			{
				CurrentValue = _input.Value;
				return;
			}
			CurrentValue = CurrentValue;
			_tween.Play(forward: true);
		}

		public void SetValueToIndex(int value)
		{
			value = GetLegal(value);
			CurrentValue = GroupIds[value];
		}

		private int GetLegal(int value)
		{
			if (value < 0)
			{
				return 0;
			}
			if (value > GroupIds.Count - 1)
			{
				return GroupIds.Count - 1;
			}
			return value;
		}
	}
}
