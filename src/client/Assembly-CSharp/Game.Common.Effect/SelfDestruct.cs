using UnityEngine;

namespace Game.Common.Effect
{
	public class SelfDestruct : MonoBehaviour
	{
		public float lifetime;

		private void Update()
		{
			if (lifetime > 0f)
			{
				lifetime -= Time.deltaTime;
			}
			else
			{
				Object.Destroy(base.gameObject);
			}
		}
	}
}
