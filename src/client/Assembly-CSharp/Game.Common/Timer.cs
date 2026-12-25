using System;
using System.Collections.Generic;
using Game.Core.Common;
using UnityEngine;

namespace Game.Common
{
	public class Timer : SingletonBase<Timer>
	{
		private Dictionary<object, float> _objStartTimeContainer = new Dictionary<object, float>();

		private Dictionary<string, float> m_TimerContainer = new Dictionary<string, float>();

		private Dictionary<string, long> m_MemoryContainer = new Dictionary<string, long>();

		public bool IsCD(object obj, float cdTime, bool autoSetNewTime = true)
		{
			if (_objStartTimeContainer.ContainsKey(obj))
			{
				if (Time.realtimeSinceStartup - _objStartTimeContainer[obj] <= cdTime)
				{
					return true;
				}
				if (autoSetNewTime)
				{
					_objStartTimeContainer[obj] = Time.realtimeSinceStartup;
				}
			}
			else if (autoSetNewTime)
			{
				_objStartTimeContainer.Add(obj, Time.realtimeSinceStartup);
			}
			return false;
		}

		public void ClearCD(object obj)
		{
			if (_objStartTimeContainer.ContainsKey(obj))
			{
				_objStartTimeContainer.Remove(obj);
			}
		}

		public void SetNewTime(object obj)
		{
			if (_objStartTimeContainer.ContainsKey(obj))
			{
				_objStartTimeContainer[obj] = Time.realtimeSinceStartup;
			}
			else
			{
				_objStartTimeContainer.Add(obj, Time.realtimeSinceStartup);
			}
		}

		public float GetExcessCDTime(object obj, float cdTime)
		{
			if (obj == null)
			{
				Debug.LogError("Error obj is Null");
				return 0f;
			}
			float num = 0f;
			if (_objStartTimeContainer.ContainsKey(obj))
			{
				num = _objStartTimeContainer[obj] + cdTime - Time.realtimeSinceStartup;
			}
			if (num <= 0f)
			{
				num = 0f;
			}
			return num;
		}

		public int GetContainerSize()
		{
			return _objStartTimeContainer.Count;
		}

		public void ClearContainer()
		{
			_objStartTimeContainer.Clear();
		}

		public void SetTimerStart(string timerName)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			long totalMemory = GC.GetTotalMemory(forceFullCollection: false);
			if (m_TimerContainer.ContainsKey(timerName))
			{
				string message = $" 錯誤!! [{timerName}] 此計時器還沒結束!! 重複使用";
				Debug.LogWarning(message);
			}
			else
			{
				m_TimerContainer.Add(timerName, realtimeSinceStartup);
				m_MemoryContainer.Add(timerName, totalMemory);
			}
		}

		public float ShowPassTime(string timerName)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			long totalMemory = GC.GetTotalMemory(forceFullCollection: false);
			if (!m_TimerContainer.ContainsKey(timerName))
			{
				string message = $" 錯誤!! [{timerName}] 沒有此計時器的名稱，請先 SetTimerStart";
				Debug.LogWarning(message);
				return 0f;
			}
			float num = m_TimerContainer[timerName];
			float num2 = realtimeSinceStartup - num;
			long num3 = m_MemoryContainer[timerName];
			string empty = string.Empty;
			long num4;
			if (totalMemory >= num3)
			{
				num4 = (totalMemory - num3) / 1024;
				empty = "增加";
			}
			else
			{
				num4 = (num3 - totalMemory) / 1024;
				empty = "減少";
			}
			if (BR.GDeveLog)
			{
				string message2 = $"[{timerName}] : 經過了 [{num2}] 秒, {empty}記憶體 [{num4}] kb, 目前記憶體 [{totalMemory / 1024}] kb";
				Debug.Log(message2);
			}
			m_TimerContainer.Remove(timerName);
			m_MemoryContainer.Remove(timerName);
			return num2;
		}
	}
}
