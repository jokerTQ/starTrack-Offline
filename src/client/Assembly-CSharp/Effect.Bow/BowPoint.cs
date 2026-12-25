using UnityEngine;

namespace Effect.Bow
{
	public class BowPoint : MonoBehaviour
	{
		public static GameObject BPObject;

		private bool once = true;

		private void Awake()
		{
			if (once)
			{
				BPObject = base.gameObject;
				once = false;
			}
		}

		private void OnEnable()
		{
			if (once)
			{
				BPObject = base.gameObject;
				once = false;
			}
		}

		private void Disable()
		{
			once = true;
		}
	}
}
