using Game.Core.Event;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleIconMouseHandler : MonoBehaviour
	{
		private UIRoleIcon[] _icons;

		private EventDispatcher<UIRoleIconEvent> _event;

		public EventDispatcher<UIRoleIconEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<UIRoleIconEvent>();
				}
				if (_icons == null)
				{
					OnEnable();
				}
				return _event;
			}
		}

		private void OnEnable()
		{
			_icons = GetComponentsInChildren<UIRoleIcon>();
			if (_icons != null)
			{
				for (int i = 0; i < _icons.Length; i++)
				{
					_icons[i].OnClickCb = Click;
					_icons[i].OnDropCb = Drop;
					_icons[i].OnLongPress = LongPress;
				}
			}
		}

		private void OnDisable()
		{
			if (_icons != null)
			{
				for (int i = 0; i < _icons.Length; i++)
				{
					_icons[i].OnClickCb = null;
					_icons[i].OnDropCb = null;
					_icons[i].OnLongPress = null;
				}
			}
		}

		private void Update()
		{
			if (_icons.Length == 0)
			{
				OnEnable();
			}
		}

		private void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			_icons = null;
		}

		private void Click(UIRoleIcon icon)
		{
			Event.Dispatch(3, new UIRoleIconEvent(icon));
		}

		private void Drop(UIRoleIcon icon, GameObject dropTarget)
		{
			Event.Dispatch(4, new UIRoleIconEvent(icon, dropTarget));
		}

		private void LongPress(UIRoleIcon icon, GameObject dropTarget)
		{
			Event.Dispatch(5, new UIRoleIconEvent(icon, dropTarget));
		}
	}
}
