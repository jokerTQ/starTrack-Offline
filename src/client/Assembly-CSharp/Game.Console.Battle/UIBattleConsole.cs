using UnityEngine;

namespace Game.Console.Battle
{
	public class UIBattleConsole : MonoBehaviour
	{
		[SerializeField]
		private UISelectKindMenu _kindState;

		[SerializeField]
		private UISelectMobMenu _mobState;

		[SerializeField]
		private UISelectConfMenu _confState;

		[SerializeField]
		private UISelectNotesMenu _noteState;

		private BattleConsoleData BCData { get; set; }

		private void Start()
		{
			BCData = new BattleConsoleData();
			_kindState.OnModeSelect = OnKindStateSelect;
			_mobState.BCData = BCData;
			_mobState.OnModeSelect = OnMobStateSelect;
			_confState.BCData = BCData;
			_confState.OnModeSelect = OnConfStateSelect;
			_noteState.BCData = BCData;
			_noteState.OnModeSelect = OnNoteStateSelect;
		}

		private void OnKindStateSelect(Mode mode)
		{
			_kindState.gameObject.SetGoActive(bActive: false);
			switch (mode)
			{
			case Mode.Custom:
				_mobState.gameObject.SetGoActive(bActive: true);
				break;
			case Mode.History:
				_noteState.IsSaver = false;
				_noteState.gameObject.SetGoActive(bActive: true);
				break;
			}
		}

		private void OnMobStateSelect(Mode mode)
		{
			_mobState.gameObject.SetGoActive(bActive: false);
			switch (mode)
			{
			case Mode.Ok:
				_confState.gameObject.SetGoActive(bActive: true);
				break;
			case Mode.Cancel:
				_kindState.gameObject.SetGoActive(bActive: true);
				BCData.JoinIds.Clear();
				break;
			}
		}

		private void OnConfStateSelect(Mode mode)
		{
			_confState.gameObject.SetGoActive(bActive: false);
			switch (mode)
			{
			case Mode.Ok:
				_kindState.gameObject.SetGoActive(bActive: true);
				break;
			case Mode.Cancel:
				_mobState.gameObject.SetGoActive(bActive: true);
				break;
			case Mode.Save:
				_noteState.IsSaver = true;
				_noteState.gameObject.SetGoActive(bActive: true);
				break;
			}
		}

		private void OnNoteStateSelect(Mode mode)
		{
			_noteState.gameObject.SetGoActive(bActive: false);
			if (_noteState.IsSaver)
			{
				if (mode == Mode.Cancel)
				{
					_confState.gameObject.SetGoActive(bActive: true);
				}
				return;
			}
			switch (mode)
			{
			case Mode.Ok:
				_confState.gameObject.SetGoActive(bActive: true);
				break;
			case Mode.Cancel:
				_kindState.gameObject.SetGoActive(bActive: true);
				break;
			}
		}
	}
}
