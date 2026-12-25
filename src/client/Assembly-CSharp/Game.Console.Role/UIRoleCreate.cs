using System;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Gui.Component.AP;
using Game.Gui.Component.Role;
using Game.Player.Gm;
using Game.Player.Role;
using UnityEngine;

namespace Game.Console.Role
{
	public class UIRoleCreate : MonoBehaviour
	{
		[SerializeField]
		private UIRoleIcon _currentIcon;

		[SerializeField]
		private UILabel _labelName;

		[SerializeField]
		private UIIntInput _inputLevel;

		[SerializeField]
		private UILabel _labelLevelGap;

		[SerializeField]
		private UIIntInput _inputNum;

		[SerializeField]
		private UIPlayTween _successTween;

		private RoleData Role => _currentIcon.UIRole.Role;

		private int MinLv { get; set; }

		private int MaxLv { get; set; }

		public Action OnCreateCb { get; set; }

		public bool IsBusy { get; set; }

		public void SetRole(RoleData role)
		{
			if (role != null && Role != role)
			{
				_currentIcon.SetData(new UIRoleData(role));
				_labelName.text = role.Name;
				_inputLevel.Value = role.level;
				R_DesignLevelRow row = RTDesignUtil.LevelForm.GetRow(Role.LevelGroup);
				MinLv = row.LvMin;
				MaxLv = row.LvMax;
				_labelLevelGap.text = $"{MinLv} ~ {MaxLv}";
			}
		}

		public void OnCreateClickCb()
		{
			if (!IsBusy)
			{
				IsBusy = true;
				SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(2, OnRoleCreate);
				SingletonBase<PlayerGm>.Instance.SendServerGmCmd($"role create {Role.id} {_inputNum.Value}");
			}
		}

		private void Start()
		{
			_currentIcon.SetData(new UIRoleData(null));
			_inputLevel.OnSubmit = OnLvSubmit;
			_inputNum.OnSubmit = OnNumSubmit;
		}

		private void OnLvSubmit()
		{
			if (_inputLevel.Value < MinLv)
			{
				_inputLevel.Value = MinLv;
			}
			if (_inputLevel.Value > MaxLv)
			{
				_inputLevel.Value = MaxLv;
			}
		}

		private void OnNumSubmit()
		{
			if (_inputNum.Value < 1)
			{
				_inputNum.Value = 1;
			}
			if (_inputNum.Value > 20)
			{
				_inputNum.Value = 20;
			}
		}

		private void OnRoleCreate(RoleEvent e)
		{
			_successTween.Play(forward: true);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(2, OnRoleCreate);
			ServerRoleUpdateEventArgs serverRoleUpdateEventArgs = (ServerRoleUpdateEventArgs)e.EventArgs;
			if (Role.level == _inputLevel.Value)
			{
				CreateRoleFinish();
				return;
			}
			for (int i = 0; i < serverRoleUpdateEventArgs.Roles.Count; i++)
			{
				int num = _inputLevel.Value - Role.level;
				SingletonBase<PlayerGm>.Instance.SendServerGmCmd($"role lvup 2 {SingletonBase<PlayerRole>.Instance.GetRolePid(serverRoleUpdateEventArgs.Roles[i].uid)} {num}");
			}
			CreateRoleFinish();
		}

		private void CreateRoleFinish()
		{
			IsBusy = false;
			OnCreateCb.SafeInvoke();
		}
	}
}
