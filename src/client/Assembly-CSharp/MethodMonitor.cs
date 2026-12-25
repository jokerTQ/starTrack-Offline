using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

internal class MethodMonitor
{
	internal struct DataLength
	{
		public int MethodName;

		public int Param;
	}

	internal enum SortKind
	{
		ByTotalCost,
		ByAvgTime,
		ByhitCount,
		ByMaxTime
	}

	private static MethodMonitor _Instance = new MethodMonitor();

	private TimeMonitor _CostTimeMonitor = default(TimeMonitor);

	private TimeMonitor _PeekCost = default(TimeMonitor);

	private DataLength _MaxLen = default(DataLength);

	private Dictionary<string, TimeMonitor> _CostTimeMap = new Dictionary<string, TimeMonitor>();

	public static MethodMonitor Instance => _Instance;

	private MethodMonitor()
	{
	}

	internal void BeginMonitor(string Param)
	{
		StackTrace stackTrace = new StackTrace();
		_CostTimeMonitor = default(TimeMonitor);
		_CostTimeMonitor.ClassName = stackTrace.GetFrame(2).GetMethod().DeclaringType.Name;
		_CostTimeMonitor.MethodName = stackTrace.GetFrame(2).GetMethod().Name;
		_CostTimeMonitor.Param = Param;
		_CostTimeMonitor.BeginTime = Time.realtimeSinceStartup;
	}

	internal void EndMonitor()
	{
		StackTrace stackTrace = new StackTrace();
		if (!(_CostTimeMonitor.ClassName != stackTrace.GetFrame(2).GetMethod().DeclaringType.Name) && !(_CostTimeMonitor.MethodName != stackTrace.GetFrame(2).GetMethod().Name))
		{
			_CostTimeMonitor.EndTime = Time.realtimeSinceStartup;
			string key = _CostTimeMonitor.ClassName + " ." + _CostTimeMonitor.MethodName + _CostTimeMonitor.Param;
			float num = _CostTimeMonitor.EndTime - _CostTimeMonitor.BeginTime;
			if (_CostTimeMap.TryGetValue(key, out var value))
			{
				value.HitCount++;
				value.TotalCost += num;
				value.AvgTime = value.TotalCost / (float)value.HitCount;
				value.PeekTime = Math.Max(value.PeekTime, num);
				_CostTimeMap[key] = value;
			}
			else
			{
				value = default(TimeMonitor);
				_CostTimeMonitor.HitCount = 1u;
				_CostTimeMonitor.TotalCost += num;
				value = _CostTimeMonitor;
				value.PeekTime = Math.Max(value.PeekTime, num);
				_CostTimeMap.Add(key, value);
			}
			if (num > _PeekCost.PeekTime)
			{
				_PeekCost = value;
			}
			_MaxLen.MethodName = Math.Max(GetIdentify(value).Length, _MaxLen.MethodName);
			_MaxLen.Param = Math.Max(value.Param.Length, _MaxLen.Param);
		}
	}

	internal string GetSimpleInfo()
	{
		return " PeekCostMethod= " + _PeekCost.ClassName + "." + _PeekCost.MethodName + "  Param=" + _PeekCost.Param + " PeekTime=" + ConvertToMillSec(_PeekCost.PeekTime);
	}

	internal void PrintMethodCost()
	{
		if (GameProfile.EnableLog)
		{
		}
	}

	private void SortData(SortKind Kind, ref TimeMonitor[] Data)
	{
		switch (Kind)
		{
		case SortKind.ByTotalCost:
			break;
		case SortKind.ByAvgTime:
			break;
		case SortKind.ByhitCount:
			break;
		case SortKind.ByMaxTime:
			break;
		}
	}

	private string GetIdentify(TimeMonitor Data)
	{
		return Data.ClassName + "." + Data.MethodName;
	}

	private bool CostTimeMore(TimeMonitor Item1, TimeMonitor Item2)
	{
		return Item1.TotalCost > Item2.TotalCost;
	}

	private bool CostAvgTimeMore(TimeMonitor Item1, TimeMonitor Item2)
	{
		return Item1.AvgTime > Item2.AvgTime;
	}

	private bool CostMaxTimeMore(TimeMonitor Item1, TimeMonitor Item2)
	{
		return Item1.PeekTime > Item2.PeekTime;
	}

	private bool CostHitcountMore(TimeMonitor Item1, TimeMonitor Item2)
	{
		return Item1.HitCount > Item2.HitCount;
	}

	private string ConvertToMillSec(float time)
	{
		return (time * 1000f).ToString("0.000") + " ms";
	}
}
