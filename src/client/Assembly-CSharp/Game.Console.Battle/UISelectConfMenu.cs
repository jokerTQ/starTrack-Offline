using System;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Component.AP;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.Dropdown;
using Game.Player.Battle;
using Game.Player.Gm;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UISelectConfMenu : MonoBehaviour
	{
		[SerializeField]
		private UIDropdown _combatStateDropdown;

		[SerializeField]
		private UIDropdown _deploymentDropdown;

		[SerializeField]
		private UIIntInput _inputLevel;

		[SerializeField]
		private UIMobIcons _mobIcons;

		[SerializeField]
		private UICheckBox _skillUnlimitedCheckbox;

		public BattleConsoleData BCData { get; set; }

		public Action<Mode> OnModeSelect { get; set; }

		public void OnOkCb()
		{
			OnModeSelect.SafeInvoke(Mode.Ok);
			string text = $"battle start 1 {BCData.CombatState} {BCData.Deployment} {BCData.Lv}";
			for (int i = 0; i < BCData.JoinIds.Count; i++)
			{
				text = $"{text} {BCData.JoinIds[i]}";
			}
			SingletonBase<ConsoleManager>.Instance.Switch();
			SingletonBase<PlayerGm>.Instance.SendServerGmCmd(text);
		}

		public void OnCancelCb()
		{
			OnModeSelect.SafeInvoke(Mode.Cancel);
		}

		public void OnSaveCb()
		{
			OnModeSelect.SafeInvoke(Mode.Save);
		}

		private void OnEnable()
		{
			_mobIcons.BCData = BCData;
			_mobIcons.Enable(BCData.JoinIds);
			_combatStateDropdown.OnSelectCb = OnCombatStateSelect;
			_combatStateDropdown.ID = BCData.CombatState;
			_deploymentDropdown.OnSelectCb = OnDeploymentSelect;
			_deploymentDropdown.ID = BCData.Deployment;
			_inputLevel.OnSubmit = OnLvSubmit;
			_inputLevel.Value = BCData.Lv;
			_skillUnlimitedCheckbox.OnValueChange = OnUnlimited;
			_skillUnlimitedCheckbox.Value = SingletonBase<PlayerBattle>.Instance.IsUnlimited;
		}

		private void OnCombatStateSelect(int id)
		{
			BCData.CombatState = id;
		}

		private void OnDeploymentSelect(int id)
		{
			BCData.Deployment = id;
		}

		private void OnLvSubmit()
		{
			if (_inputLevel.Value < 1)
			{
				_inputLevel.Value = 1;
			}
			if (_inputLevel.Value > 100)
			{
				_inputLevel.Value = 100;
			}
			BCData.Lv = _inputLevel.Value;
		}

		private void OnUnlimited()
		{
			SingletonBase<PlayerGm>.Instance.SendServerGmCmd("skill unlimited");
		}
	}
}
