using Game.Core.Event;
using UnityEngine;

namespace Game.Avg.Event
{
	public class AvgUIButtonEvent : EventBase
	{
		public const int CLICK = 1;

		public const int PRESS = 2;

		public const int ROLLIN = 3;

		public const int ROLLOUT = 4;

		public GameObject Sender { get; private set; }

		public AvgUIButtonEvent(GameObject sender)
		{
			Sender = sender;
		}
	}
}
