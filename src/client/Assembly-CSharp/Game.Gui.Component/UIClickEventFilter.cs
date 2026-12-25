using Game.Core.Util;
using UnityEngine;

namespace Game.Gui.Component
{
	public class UIClickEventFilter : MonoBehaviour
	{
		private UICamera _uiCamera;

		private UICamera.MouseOrTouch _mouseInfo = new UICamera.MouseOrTouch();

		private ClickType _inputType;

		private UICamera UICamera
		{
			get
			{
				if (!_uiCamera)
				{
					_uiCamera = GetComponent<UICamera>();
				}
				return _uiCamera;
			}
		}

		private bool UICameraEnabled
		{
			get
			{
				return UICamera.enabled;
			}
			set
			{
				if (UICamera.enabled != value)
				{
					UICamera.enabled = value;
				}
			}
		}

		private bool IsMouse { get; set; }

		private bool IsDuplicateInput
		{
			get
			{
				int num = 0;
				num += (Input.GetMouseButtonDown(0) ? 1 : 0);
				num += (Input.GetMouseButtonDown(1) ? 1 : 0);
				num += (Input.GetMouseButtonDown(2) ? 1 : 0);
				IsMouse = num != 0;
				_inputType = ClickType.Left;
				_inputType = ((!Input.GetMouseButtonDown(1)) ? _inputType : ClickType.Right);
				_inputType = ((!Input.GetMouseButtonDown(2)) ? _inputType : ClickType.Mid);
				return num > 1;
			}
		}

		private void Update()
		{
			if (IsDuplicateInput)
			{
				UICameraEnabled = false;
			}
			else if (IsMouse)
			{
				_mouseInfo.pos = Input.mousePosition;
				UICamera.Raycast(_mouseInfo);
				UICameraEnabled = CheckClickTypeSame(_mouseInfo.current);
			}
			else
			{
				UICameraEnabled = true;
			}
		}

		private bool CheckClickTypeSame(GameObject target)
		{
			if (!target || target == UICamera.fallThrough)
			{
				return false;
			}
			UIClickEventConf component = target.GetComponent<UIClickEventConf>();
			if (!component)
			{
				return _inputType == ClickType.Left;
			}
			return BitwiseFlagHelper.HasFlag((int)component.Type, (int)_inputType);
		}
	}
}
