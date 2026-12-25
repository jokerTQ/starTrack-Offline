using UnityEngine;

namespace Game.Core.Common
{
	public sealed class SingletonTracker : MonoBehaviour
	{
		public float CreateTime { get; private set; }

		public float UpTime => Time.realtimeSinceStartup - CreateTime;

		private void Awake()
		{
			CreateTime = Time.realtimeSinceStartup;
		}
	}
}
