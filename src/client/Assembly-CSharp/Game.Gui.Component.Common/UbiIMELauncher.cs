using UnityEngine;

namespace Game.Gui.Component.Common
{
	[RequireComponent(typeof(UIInputFocusChecker))]
	public class UbiIMELauncher : MonoBehaviour
	{
		private UIInput _input;

		private void Awake()
		{
			GetComponent<UIInputFocusChecker>();
			AccessUILabel();
		}

		private void OnClick()
		{
		}

		private void AccessUILabel()
		{
			if (_input == null)
			{
				_input = base.gameObject.GetComponent<UIInput>();
			}
		}
	}
}
