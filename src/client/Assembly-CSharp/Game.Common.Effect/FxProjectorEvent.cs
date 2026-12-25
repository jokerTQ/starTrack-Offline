using Game.Core.Event;
using UnityEngine;

namespace Game.Common.Effect
{
	public sealed class FxProjectorEvent : EventBase
	{
		public GameObject gameObject;

		public FxProjectorEvent()
		{
		}

		public FxProjectorEvent(GameObject go)
		{
			gameObject = go;
		}
	}
}
