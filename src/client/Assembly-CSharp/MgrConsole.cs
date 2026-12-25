using System.Collections.Generic;
using UnityEngine;

public static class MgrConsole
{
	private struct RAppCBInfo
	{
		internal Application.LogCallback FCB;

		internal bool FThreaded;

		internal RAppCBInfo(Application.LogCallback cb, bool bThreaded)
		{
			FCB = cb;
			FThreaded = bThreaded;
		}
	}

	private static bool _EnableExtLogCallback = true;

	private static Dictionary<MonoBehaviour, RAppCBInfo> _mTmpAppLogCbInfoMap;

	public static bool EnableExtLogCallback
	{
		get
		{
			return _EnableExtLogCallback;
		}
		set
		{
			if (_EnableExtLogCallback != value)
			{
				_EnableExtLogCallback = value;
				OnModifyEnableFlag(_EnableExtLogCallback);
			}
		}
	}

	public static void SetToUnity(MonoBehaviour cMono, Application.LogCallback cb, bool bThreaded = false)
	{
		cbInfoRec(cMono, cb, bThreaded);
		HandleSetToUnity(cb, bThreaded);
	}

	public static void DelFromUnity(MonoBehaviour cMono)
	{
		if (_mTmpAppLogCbInfoMap != null && _mTmpAppLogCbInfoMap.Count > 0 && _mTmpAppLogCbInfoMap.TryGetValue(cMono, out var value))
		{
			_mTmpAppLogCbInfoMap.Remove(cMono);
			HandleDelFromUnity(value.FCB, value.FThreaded);
		}
	}

	private static void HandleSetToUnity(Application.LogCallback cb, bool bThreaded = false)
	{
		if (EnableExtLogCallback)
		{
			BR.AddLogCallBack(cb, bThreaded);
		}
	}

	private static void HandleDelFromUnity(Application.LogCallback cb, bool bThreaded = false)
	{
		BR.DelLogCallBack(cb);
	}

	private static void cbInfoRec(MonoBehaviour cs, Application.LogCallback cb, bool bThreaded)
	{
		if (_mTmpAppLogCbInfoMap == null)
		{
			_mTmpAppLogCbInfoMap = new Dictionary<MonoBehaviour, RAppCBInfo>();
		}
		if (!_mTmpAppLogCbInfoMap.ContainsKey(cs))
		{
			_mTmpAppLogCbInfoMap.Add(cs, new RAppCBInfo(cb, bThreaded));
		}
		else
		{
			_mTmpAppLogCbInfoMap[cs] = new RAppCBInfo(cb, bThreaded);
		}
	}

	private static void OnModifyEnableFlag(bool bEnable)
	{
		if (_mTmpAppLogCbInfoMap == null || _mTmpAppLogCbInfoMap.Count <= 0)
		{
			return;
		}
		List<MonoBehaviour> list = new List<MonoBehaviour>();
		using (Dictionary<MonoBehaviour, RAppCBInfo>.Enumerator enumerator = _mTmpAppLogCbInfoMap.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.Key)
				{
					list.Add(enumerator.Current.Key);
					continue;
				}
				RAppCBInfo value = enumerator.Current.Value;
				if (bEnable)
				{
					HandleSetToUnity(value.FCB, value.FThreaded);
				}
				else
				{
					HandleDelFromUnity(value.FCB, value.FThreaded);
				}
			}
		}
		if (list.Count > 0)
		{
			RefreshTmpMap(list);
		}
	}

	private static void RefreshTmpMap(List<MonoBehaviour> _removeLst)
	{
		for (int num = _removeLst.Count - 1; num >= 0; num--)
		{
			_mTmpAppLogCbInfoMap.Remove(_removeLst[num]);
		}
		_removeLst.Clear();
	}
}
