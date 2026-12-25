#define LOG_DEBUG
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIInputFocusChecker : MonoBehaviour
	{
		public static int unfocusCnt;

		private UIInput _input;

		private void Awake()
		{
			AccessUILabel();
		}

		private void OnDisable()
		{
			if (_input != null)
			{
				_input.RemoveFocus();
				_input.value = string.Empty;
				UIInput.selection = null;
			}
		}

		private void AccessUILabel()
		{
			if (_input == null)
			{
				_input = base.gameObject.GetComponent<UIInput>();
			}
		}

		private void OnSelect(bool isSelected)
		{
			AccessUILabel();
			bool mouseButton = Input.GetMouseButton(1);
			Log.Debug("*** onselect:{0} mouse button:{1}", isSelected, mouseButton);
			if (!mouseButton)
			{
				return;
			}
			if (!isSelected)
			{
				unfocusCnt++;
				return;
			}
			unfocusCnt--;
			if (unfocusCnt < 0)
			{
				unfocusCnt = 0;
			}
		}
	}
}
