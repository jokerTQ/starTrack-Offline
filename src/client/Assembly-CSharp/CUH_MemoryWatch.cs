using System;
using System.Collections.Generic;
using Game.Utility;
using UnityEngine;

public class CUH_MemoryWatch : CDrawGUIBase
{
	public enum E_ShowSizeKind
	{
		Byte,
		KB,
		MB
	}

	private class COneLvMemRec
	{
		internal uint MemAvg;

		internal uint Mem1st;

		internal uint MemHistoryMax;

		internal uint UseAvg;

		internal uint Use1st;

		internal uint UseHistoryMax;

		private int _miCurrCnt = -1;

		private bool _mbRec;

		private uint[] _muiMemRec = new uint[7];

		private uint[] _muiUseRec = new uint[7];

		private long _mi64MemTotal;

		private long _mi64UseTotal;

		internal string FLastStackTrace;

		private bool IsOverOnce => _miCurrCnt >= 7;

		private int CurrRecIndex => _miCurrCnt % 7;

		internal COneLvMemRec()
		{
			Rec();
		}

		~COneLvMemRec()
		{
			_muiMemRec = null;
			_muiUseRec = null;
		}

		public string ToString(E_ShowSizeKind eShowKind)
		{
			string text = "首次:";
			string text2 = "平均:";
			string text3 = "最大:";
			string text4 = " (總次=" + (_miCurrCnt + 1) + ")";
			switch (eShowKind)
			{
			case E_ShowSizeKind.KB:
				text = text + "Used[" + Use1st / 1024 + "KB]";
				text = text + "Mono[" + Mem1st / 1024 + "KB]";
				text2 = text2 + "Used[" + UseAvg / 1024 + "KB]";
				text2 = text2 + "Mono[" + MemAvg / 1024 + "KB]";
				text3 = text3 + "Used[" + UseHistoryMax / 1024 + "KB]";
				text3 = text3 + "Mono[" + MemHistoryMax / 1024 + "KB]";
				break;
			case E_ShowSizeKind.MB:
				text = text + "Used[" + Use1st / 1048576 + "MB]";
				text = text + "Mono[" + Mem1st / 1048576 + "MB]";
				text2 = text2 + "Used[" + UseAvg / 1048576 + "MB]";
				text2 = text2 + "Mono[" + MemAvg / 1048576 + "MB]";
				text3 = text3 + "Used[" + UseHistoryMax / 1048576 + "MB]";
				text3 = text3 + "Mono[" + MemHistoryMax / 1048576 + "MB]";
				break;
			default:
				text = text + "Used[" + Use1st + "B]";
				text = text + "Mono[" + Mem1st + "B]";
				text2 = text2 + "Used[" + UseAvg + "B]";
				text2 = text2 + "Mono[" + MemAvg + "B]";
				text3 = text3 + "Used[" + UseHistoryMax + "B]";
				text3 = text3 + "Mono[" + MemHistoryMax + "B]";
				break;
			}
			return GlobalFunc.CombineStr(text, ", ", text2, ", ", text3, " ", text4);
		}

		internal bool Rec()
		{
			if (_mbRec)
			{
				return false;
			}
			_mbRec = true;
			_miCurrCnt++;
			if (_miCurrCnt >= 2147483646)
			{
				_miCurrCnt = 0;
			}
			if (IsOverOnce)
			{
				_mi64MemTotal -= _muiMemRec[CurrRecIndex];
				_mi64UseTotal -= _muiUseRec[CurrRecIndex];
			}
			_muiUseRec[CurrRecIndex] = Profiler.GetMonoUsedSize();
			_muiMemRec[CurrRecIndex] = Profiler.GetMonoHeapSize();
			if (_muiMemRec[CurrRecIndex] == 0)
			{
				Debug.LogWarning("Profiler.GetMonoHeapSize() == 0 ?");
			}
			FLastStackTrace = GlobalFunc.GetTraceMethodName(20, 0, ";");
			return true;
		}

		private void subProcOneKind(uint uiNew, ref uint[] aryTarget, ref uint uiRef1st, ref uint uiRefMax, ref long uiRefTot, ref uint uiRefAvg)
		{
			if (uiNew > aryTarget[CurrRecIndex])
			{
				aryTarget[CurrRecIndex] = uiNew - aryTarget[CurrRecIndex];
			}
			else
			{
				aryTarget[CurrRecIndex] = 0u;
			}
			if (_miCurrCnt == 0)
			{
				uiRef1st = aryTarget[CurrRecIndex];
			}
			if (aryTarget[CurrRecIndex] > uiRefMax)
			{
				uiRefMax = aryTarget[CurrRecIndex];
			}
			uiRefTot += aryTarget[CurrRecIndex];
			uiRefAvg = Convert.ToUInt32(uiRefTot / ((!IsOverOnce) ? (CurrRecIndex + 1) : 7));
		}

		internal uint End()
		{
			subProcOneKind(Profiler.GetMonoHeapSize(), ref _muiMemRec, ref Mem1st, ref MemHistoryMax, ref _mi64MemTotal, ref MemAvg);
			subProcOneKind(Profiler.GetMonoUsedSize(), ref _muiUseRec, ref Use1st, ref UseHistoryMax, ref _mi64UseTotal, ref UseAvg);
			_mbRec = false;
			return Mem1st;
		}
	}

	private const int c_div_kb = 1024;

	private const int c_div_mb = 1048576;

	private const int c_max_rec_ary_num = 7;

	private const int c_max_loop = 2147483646;

	private Dictionary<string, COneLvMemRec> _mtRecMap = new Dictionary<string, COneLvMemRec>();

	public E_ShowSizeKind _ShowKind = E_ShowSizeKind.MB;

	public int _iShowUsedFirst;

	public int _iShowUsedHistory = 10485760;

	public int _iShowUsedAvg;

	public int _iShowHeapFirst;

	public int _iShowHeapHistory = 8388608;

	public int _iShowHeapAvg;

	public static CUH_MemoryWatch DoCreate(string strObjName)
	{
		CUH_MemoryWatch cUH_MemoryWatch = null;
		GameObject gameObject = GameObject.Find(strObjName);
		if (gameObject == null)
		{
			gameObject = new GameObject(strObjName);
		}
		if (gameObject != null)
		{
			cUH_MemoryWatch = gameObject.GetComponent<CUH_MemoryWatch>();
			if (cUH_MemoryWatch == null)
			{
				cUH_MemoryWatch = gameObject.AddComponent<CUH_MemoryWatch>();
				Profiler.enabled = true;
				Profiler.GetMonoHeapSize();
			}
		}
		return cUH_MemoryWatch;
	}

	private void OnDestroy()
	{
		_mtRecMap.Clear();
		_mtRecMap = null;
	}

	protected override bool Enable()
	{
		return BR.GDeveMemoryWatch;
	}

	private bool PassShowCheck(int iCond, uint uiCheck)
	{
		return iCond > 0 && uiCheck >= Convert.ToUInt32(iCond);
	}

	private bool PassAnyShowCheck(COneLvMemRec rec)
	{
		return PassShowCheck(_iShowUsedFirst, rec.Use1st) || PassShowCheck(_iShowUsedAvg, rec.UseAvg) || PassShowCheck(_iShowUsedHistory, rec.UseHistoryMax) || PassShowCheck(_iShowHeapHistory, rec.Mem1st) || PassShowCheck(_iShowHeapHistory, rec.MemAvg) || PassShowCheck(_iShowHeapHistory, rec.MemHistoryMax);
	}

	protected override bool RefreshShowList()
	{
		if (_mtRecMap.Count <= 0)
		{
			return false;
		}
		if (m_tShowList == null)
		{
			m_tShowList = new List<string>();
		}
		m_tShowList.Clear();
		using (Dictionary<string, COneLvMemRec>.Enumerator enumerator = _mtRecMap.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				int num = 0;
				if (PassAnyShowCheck(enumerator.Current.Value))
				{
					num++;
				}
				if (_iShowHeapAvg == _iShowHeapHistory && _iShowHeapHistory == _iShowHeapFirst && _iShowHeapFirst == _iShowUsedAvg && _iShowUsedAvg == _iShowUsedFirst && _iShowUsedFirst == _iShowUsedHistory && _iShowUsedHistory == 0)
				{
					num++;
				}
				if (num != 0)
				{
					m_tShowList.Add(enumerator.Current.Key + " : " + enumerator.Current.Value.ToString(_ShowKind));
				}
			}
		}
		return true;
	}

	public void DoRecMem(string strRecName)
	{
		if (_mtRecMap.ContainsKey(strRecName))
		{
			if (!_mtRecMap[strRecName].Rec())
			{
				Debug.LogWarning(strRecName + "在預期之外被反覆調用，最後調用追蹤: " + _mtRecMap[strRecName].FLastStackTrace);
			}
		}
		else
		{
			_mtRecMap.Add(strRecName, new COneLvMemRec());
		}
		DoRefreshShow();
	}

	public bool DoEndRecMem(string strRecName)
	{
		if (_mtRecMap.ContainsKey(strRecName))
		{
			_mtRecMap[strRecName].End();
			if (PassAnyShowCheck(_mtRecMap[strRecName]))
			{
				return true;
			}
		}
		DoRefreshShow();
		return false;
	}
}
