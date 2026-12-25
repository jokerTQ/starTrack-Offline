using System;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using Game.Player.Battle;
using Game.Player.Gm;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UISelectKindMenu : MonoBehaviour
	{
		[SerializeField]
		private UIButton _customBtn;

		[SerializeField]
		private UIButton _designBtn;

		[SerializeField]
		private UIButton _historyBtn;

		[SerializeField]
		private UICheckBox _skillUnlimitedCheckbox;

		public Action<Mode> OnModeSelect { get; set; }

		private void Start()
		{
			EventDelegate.Add(_customBtn.onClick, OnCustomBtnClick);
			EventDelegate.Add(_designBtn.onClick, OnDesignBtnClick);
			EventDelegate.Add(_historyBtn.onClick, OnHistoryBtnClick);
			_skillUnlimitedCheckbox.OnValueChange = OnUnlimited;
			_designBtn.isEnabled = false;
		}

		private void OnEnable()
		{
			_skillUnlimitedCheckbox.Value = SingletonBase<PlayerBattle>.Instance.IsUnlimited;
		}

		private void OnCustomBtnClick()
		{
			OnModeSelect.SafeInvoke(Mode.Custom);
		}

		private void OnDesignBtnClick()
		{
			OnModeSelect.SafeInvoke(Mode.Design);
		}

		private void OnHistoryBtnClick()
		{
			OnModeSelect.SafeInvoke(Mode.History);
		}

		private void OnUnlimited()
		{
			SingletonBase<PlayerGm>.Instance.SendServerGmCmd("skill unlimited");
		}
	}
}
