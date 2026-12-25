using System;
using Game.Core.Extension;
using Game.Gui.Component.AP;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Console.Role
{
	public class UIRoleSearch : MonoBehaviour
	{
		private static readonly int MIN_RARITY = 1;

		private static readonly int MAX_RARITY = 6;

		[SerializeField]
		private UICheckBox _groupCheckBox;

		[SerializeField]
		private UIGroupCtrl _groupCtrl;

		[SerializeField]
		private UICheckBox _rarityCheckBox;

		[SerializeField]
		private UIIntInput _inputRarity;

		private UIRolesMenuRule _rule;

		private Action _callback;

		public void Init(UIRolesMenuRule rule, Action cb)
		{
			_groupCtrl.Init();
			_rule = rule;
			_callback = cb;
		}

		public void OnSearchClickCb()
		{
			_rule.IsRoleGroup = _groupCheckBox.Value;
			_rule.RoleGroupID = _groupCtrl.CurrentValue;
			_rule.IsRarity = _rarityCheckBox.Value;
			_rule.Rarity = _inputRarity.Value;
			_callback.SafeInvoke();
		}

		private void Start()
		{
			_inputRarity.OnSubmit = OnRaritySubmit;
		}

		private void OnRaritySubmit()
		{
			if (_inputRarity.Value < MIN_RARITY)
			{
				_inputRarity.Value = MIN_RARITY;
			}
			else if (_inputRarity.Value > MAX_RARITY)
			{
				_inputRarity.Value = MAX_RARITY;
			}
		}
	}
}
