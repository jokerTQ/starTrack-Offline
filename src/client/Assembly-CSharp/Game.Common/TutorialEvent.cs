using Game.Core.Event;
using UnityEngine;

namespace Game.Common
{
	public sealed class TutorialEvent : EventBase
	{
		public GameObject[] ToggleTargets { get; set; }

		public TutorialEvent(GameObject[] toggleTargets)
		{
			ToggleTargets = toggleTargets;
		}
	}
}
