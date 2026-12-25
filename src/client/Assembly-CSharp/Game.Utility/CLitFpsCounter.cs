using UnityEngine;

namespace Game.Utility
{
	public class CLitFpsCounter
	{
		internal int TargetFPS;

		private float _mfTimeA;

		private int _miFps;

		private int _miLastFPS;

		public int Last => _miLastFPS;

		public CLitFpsCounter()
		{
			_mfTimeA = Time.timeSinceLevelLoad;
		}

		public void DoUpdate()
		{
			if (Time.timeSinceLevelLoad - _mfTimeA <= 1f)
			{
				_miFps++;
				return;
			}
			_miLastFPS = _miFps + 1;
			_mfTimeA = Time.timeSinceLevelLoad;
			_miFps = 0;
		}
	}
}
