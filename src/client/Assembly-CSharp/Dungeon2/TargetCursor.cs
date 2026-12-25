using UnityEngine;

namespace Dungeon2
{
	public class TargetCursor : MonoBehaviour
	{
		private static readonly Vector3 _HIDE = new Vector3(100000f, 100000f, 100000f);

		public void Hide()
		{
			base.transform.position = _HIDE;
		}

		public void Show(Vector3 target)
		{
			target.y += 0.1f;
			base.transform.position = target;
		}
	}
}
