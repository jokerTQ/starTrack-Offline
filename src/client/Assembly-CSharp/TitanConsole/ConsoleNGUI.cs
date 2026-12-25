using UnityEngine;

namespace TitanConsole
{
	public class ConsoleNGUI : MonoBehaviour
	{
		public ConsoleUITextList textList;

		public UIInput input;

		private bool clearOnSubmit = true;

		private bool _dirty;

		private float _nextUpdate;

		private void Awake()
		{
			Console.OnOutput += OnOutput;
			EventDelegate.Add(input.onChange, OnChange);
		}

		private void Update()
		{
			if (Time.time >= _nextUpdate)
			{
				_nextUpdate = Time.time + 1f;
				if (_dirty && base.gameObject.activeInHierarchy)
				{
					_dirty = false;
					textList.force_rebuild();
				}
			}
			if (UICamera.inputHasFocus)
			{
				if (Input.GetKeyDown(KeyCode.UpArrow))
				{
					input.value = Console.GetPreviousHistory();
				}
				else if (Input.GetKeyDown(KeyCode.DownArrow))
				{
					input.value = Console.GetNextHistory();
				}
				else if (Input.GetKeyDown(KeyCode.Escape))
				{
					input.isSelected = false;
				}
			}
		}

		private void OnDestroy()
		{
			Console.OnOutput -= OnOutput;
			EventDelegate.Remove(input.onChange, OnChange);
		}

		private void OnEnable()
		{
			input.value = string.Empty;
			Console.resetHistoryPosition();
		}

		private void OnChange()
		{
		}

		private void OnOutput(string line)
		{
			if (!BR.IsShuttingdown)
			{
				textList.add_and_do_not_rebuild(line);
				_dirty = true;
			}
		}

		public void OnInput()
		{
			string value = input.value;
			if (!string.IsNullOrEmpty(value))
			{
				Console.Eval(value);
				Console.AddHistory(value);
				if (clearOnSubmit)
				{
					input.value = string.Empty;
				}
			}
		}
	}
}
