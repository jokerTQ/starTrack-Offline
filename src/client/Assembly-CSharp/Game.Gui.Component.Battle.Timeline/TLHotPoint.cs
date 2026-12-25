using UnityEngine;

namespace Game.Gui.Component.Battle.Timeline
{
	public class TLHotPoint : MonoBehaviour
	{
		[SerializeField]
		private int _depth = 100;

		[SerializeField]
		[Range(0f, 1f)]
		private int _alpha = 1;

		public int Depth => _depth;

		public float Alpha => _alpha;

		public int GetDepth(int conf)
		{
			return _depth - conf;
		}
	}
}
