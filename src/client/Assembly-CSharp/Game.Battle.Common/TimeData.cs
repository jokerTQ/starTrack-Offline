using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Battle.Common
{
	public class TimeData
	{
		private Action CallBack { get; set; }

		private float EndTime { get; set; }

		public bool TimeOut => Time.time >= EndTime;

		public TimeData(float time, Action callBack)
		{
			EndTime = Time.time + time;
			CallBack = callBack;
		}

		public void Excute()
		{
			CallBack.SafeInvoke();
			CallBack = null;
		}
	}
}
