using Game.Core.Event;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIClickEvent : EventBase
	{
		public UIClick sender;

		public GameObject gameObject;

		public UIClickEvent()
		{
		}

		public UIClickEvent(UIClick sender)
		{
			this.sender = sender;
			gameObject = sender.gameObject;
		}
	}
}
