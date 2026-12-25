using System;
using UnityEngine;

namespace Game.Utility
{
	public class CLitAutoGC
	{
		private const float c_update_interval = 2f;

		private const uint c_mb_unit = 1048576u;

		private const uint c_default_gc_diff = 3145728u;

		private const uint c_mem_diff_div = 2u;

		private float _mfUpdateTime;

		private uint _mUnusedHeap;

		private uint _muiGCTrigMem;

		private bool _mbGetGCTrigNextUpdate;

		public CLitAutoGC()
		{
			_muiGCTrigMem = 3145728u;
			RefreshUpdateTime(Time.time);
			UpdateRecUnusedHeap();
		}

		private void RefreshUpdateTime(float fNow)
		{
			_mfUpdateTime = fNow + 2f;
		}

		private bool UpdateRecUnusedHeap()
		{
			_mUnusedHeap = Profiler.GetMonoHeapSize() - Profiler.GetMonoUsedSize();
			return _mUnusedHeap < _muiGCTrigMem;
		}

		private void UpdateGetNewGCMem()
		{
			if (_mbGetGCTrigNextUpdate)
			{
				_mbGetGCTrigNextUpdate = false;
				uint num = Profiler.GetMonoHeapSize() - Profiler.GetMonoUsedSize();
				uint num2 = Convert.ToUInt32(num / 2);
				if (num2 > 3145728)
				{
					_muiGCTrigMem = num2;
				}
			}
		}

		private void ProcCallGC()
		{
			GC.Collect(0, GCCollectionMode.Forced);
			GC.Collect(2, GCCollectionMode.Forced);
			_mbGetGCTrigNextUpdate = true;
		}

		public void DoUpdate()
		{
			UpdateGetNewGCMem();
			float time = Time.time;
			if (!(_mfUpdateTime > time))
			{
				RefreshUpdateTime(time);
				if (UpdateRecUnusedHeap())
				{
					ProcCallGC();
				}
			}
		}
	}
}
