using System.Collections.Generic;
using UnityEngine;

public class CRunTimeCounter : CDrawGUIBase
{
	private const byte C_DoCalcTimes = 12;

	public float _fShowUpperAvg = 10f;

	private Dictionary<string, COneProcTimeCounter> m_tRecObjMap;

	private Dictionary<string, COneProcTimeCounter> RecMap
	{
		get
		{
			if (m_tRecObjMap == null)
			{
				m_tRecObjMap = new Dictionary<string, COneProcTimeCounter>();
			}
			return m_tRecObjMap;
		}
	}

	private void OnDestroy()
	{
		if (m_tRecObjMap != null && m_tRecObjMap.Count > 0)
		{
			using (Dictionary<string, COneProcTimeCounter>.ValueCollection.Enumerator enumerator = m_tRecObjMap.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current != null)
					{
						enumerator.Current.Dispose();
					}
				}
			}
			m_tRecObjMap.Clear();
		}
		m_tRecObjMap = null;
	}

	private float GetRec(string strIndexName)
	{
		if (!RecMap.ContainsKey(strIndexName))
		{
			return 0f;
		}
		return RecMap[strIndexName].GetAvgProcTime();
	}

	private COneProcTimeCounter GetRecObj(string strIdxName)
	{
		if (RecMap.Count <= 0)
		{
			return null;
		}
		if (!RecMap.ContainsKey(strIdxName))
		{
			return null;
		}
		return RecMap[strIdxName];
	}

	private COneProcTimeCounter GetOrCreateCounter(string strIndexName)
	{
		COneProcTimeCounter cOneProcTimeCounter = GetRecObj(strIndexName);
		if (cOneProcTimeCounter == null)
		{
			cOneProcTimeCounter = new COneProcTimeCounter(strIndexName, 12);
			RecMap.Add(strIndexName, cOneProcTimeCounter);
		}
		return cOneProcTimeCounter;
	}

	protected override bool Enable()
	{
		return BR.GDeveTimerCount;
	}

	protected override bool RefreshShowList()
	{
		if (RecMap.Count <= 0)
		{
			return false;
		}
		if (m_tShowList == null)
		{
			m_tShowList = new List<string>();
		}
		m_tShowList.Clear();
		using (Dictionary<string, COneProcTimeCounter>.Enumerator enumerator = RecMap.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				float avgProcTime = enumerator.Current.Value.GetAvgProcTime();
				if (!(avgProcTime < _fShowUpperAvg))
				{
					string item = enumerator.Current.Key + ": " + avgProcTime.ToString("F2") + "ms";
					m_tShowList.Add(item);
				}
			}
		}
		return true;
	}

	public static CRunTimeCounter DoCreate(string strObjName)
	{
		CRunTimeCounter cRunTimeCounter = null;
		GameObject gameObject = GameObject.Find(strObjName);
		if (gameObject == null)
		{
			gameObject = new GameObject(strObjName);
		}
		if (gameObject != null)
		{
			cRunTimeCounter = gameObject.GetComponent<CRunTimeCounter>();
			if (cRunTimeCounter == null)
			{
				cRunTimeCounter = gameObject.AddComponent<CRunTimeCounter>();
			}
		}
		return cRunTimeCounter;
	}

	public void TimeStart(string strIndexName)
	{
		COneProcTimeCounter orCreateCounter = GetOrCreateCounter(strIndexName);
		orCreateCounter.DoStart();
		DoRefreshShow();
	}

	public void TimeEnd(string strIndexName)
	{
		COneProcTimeCounter orCreateCounter = GetOrCreateCounter(strIndexName);
		orCreateCounter.DoStop();
		DoRefreshShow();
	}
}
