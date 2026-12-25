using UnityEngine;

namespace Game.Common
{
	public class ObjectFollow : MonoBehaviour
	{
		public Transform Target;

		public bool followX;

		public bool followY;

		public bool followZ;

		private void Update()
		{
			OnFollow();
		}

		private void OnFollow()
		{
			if (!(Target == null) && !(base.transform.position == Target.position))
			{
				Vector3 position = base.transform.position;
				if (followX)
				{
					position.x = Target.position.x;
				}
				if (followY)
				{
					position.y = Target.position.y;
				}
				if (followZ)
				{
					position.z = Target.position.z;
				}
				base.transform.position = position;
			}
		}
	}
}
