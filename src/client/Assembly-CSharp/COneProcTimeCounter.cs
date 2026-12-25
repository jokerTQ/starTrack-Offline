using System;
using System.Diagnostics;

public class COneProcTimeCounter : IDisposable
{
	private string mstrWatchKey;

	private long[] m_aryTimeRec;

	private byte m_byMaxAry = 10;

	private byte m_byCurrentIdx;

	private bool m_bOverOnce;

	private Stopwatch m_tTimeWatcher;

	internal string Name => mstrWatchKey;

	public COneProcTimeCounter(string strMyKey, byte iDoCalcTimes)
	{
		mstrWatchKey = strMyKey;
		m_byMaxAry = iDoCalcTimes;
		m_aryTimeRec = new long[m_byMaxAry];
		m_tTimeWatcher = new Stopwatch();
	}

	public void Dispose()
	{
		m_aryTimeRec = null;
		m_tTimeWatcher = null;
	}

	public void DoStart()
	{
		m_tTimeWatcher.Reset();
		m_tTimeWatcher.Start();
	}

	public void DoStop()
	{
		m_tTimeWatcher.Stop();
		m_byCurrentIdx++;
		if (m_byCurrentIdx >= m_byMaxAry)
		{
			if (!m_bOverOnce)
			{
				m_bOverOnce = true;
			}
			m_byCurrentIdx = 0;
		}
		m_aryTimeRec[m_byCurrentIdx] = m_tTimeWatcher.ElapsedMilliseconds;
	}

	public float GetAvgProcTime()
	{
		if (m_aryTimeRec.Length <= 0)
		{
			return 0f;
		}
		long num = 0L;
		for (int i = 0; i < m_byMaxAry; i++)
		{
			num += m_aryTimeRec[i];
		}
		float num2 = (int)((!m_bOverOnce) ? m_byCurrentIdx : m_byMaxAry);
		return (float)num / num2;
	}
}
