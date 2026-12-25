using Game.Gui.Component.Common.Dropdown;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UINoteInfo : MonoBehaviour
	{
		[SerializeField]
		private UIInput _inputName;

		[SerializeField]
		private UIDropdown _combatStateDropdown;

		[SerializeField]
		private UIDropdown _deploymentDropdown;

		[SerializeField]
		private UILabel _levelLabel;

		[SerializeField]
		private UIMobIcons _mobIcons;

		[SerializeField]
		private UIPlayTween _inputNameTweener;

		private BattleConsoleData BCData { get; set; }

		public void UpdateInfo(BattleConsoleData data)
		{
			BCData = data;
			_inputName.value = BCData.Name;
			_combatStateDropdown.ID = BCData.CombatState;
			_deploymentDropdown.ID = BCData.Deployment;
			_levelLabel.text = BCData.Lv.ToString();
			_mobIcons.BCData = BCData;
			_mobIcons.Enable(BCData.JoinIds);
		}

		public void UpdateInfoByMemento(BattleConsoleData data, int id)
		{
			BCData = data;
			Memento memento = BCData.Mementos[id];
			_inputName.value = memento.Name;
			_combatStateDropdown.ID = memento.CombatState;
			_deploymentDropdown.ID = memento.Deployment;
			_levelLabel.text = memento.Lv.ToString();
			_mobIcons.BCData = BCData;
			_mobIcons.Enable(memento.JoinIds);
		}

		public void PlayNameNotify()
		{
			_inputNameTweener.Play(forward: true);
		}

		private void Awake()
		{
			_inputName.onSubmit.Add(new EventDelegate(OnInput));
			_inputName.onChange.Add(new EventDelegate(OnInput));
		}

		private void OnInput()
		{
			BCData.Name = _inputName.value;
		}
	}
}
