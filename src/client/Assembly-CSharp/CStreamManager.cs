using System;
using System.Collections.Generic;
using System.IO;
using TitanUtil;
using UnityEngine;

public class CStreamManager : MonoBehaviour, IWWWKeeper
{
	private static CStreamManager _instance;

	private Dictionary<string, COneStream> mtStreamMap;

	private Dictionary<string, List<UnityEngine.Object>> mtUrlKeeperMap;

	public static CStreamManager Instance
	{
		get
		{
			return _instance;
		}
		private set
		{
			if ((bool)_instance && _instance != value)
			{
				BR.KillObject(_instance, bUseImmediate: true);
			}
			_instance = value;
		}
	}

	public static void OnQuit()
	{
		Instance = null;
	}

	private void Awake()
	{
		Instance = this;
		if (mtStreamMap == null)
		{
			mtStreamMap = new Dictionary<string, COneStream>();
		}
		if (mtUrlKeeperMap == null)
		{
			mtUrlKeeperMap = new Dictionary<string, List<UnityEngine.Object>>();
		}
	}

	private void OnDestroy()
	{
		DoClearAllStreams();
		mtStreamMap = null;
		mtUrlKeeperMap.Clear();
		mtUrlKeeperMap = null;
		if (_instance == this)
		{
			_instance = null;
		}
	}

	private int _subRemUrlKeeperMap(List<string> tRemUrls)
	{
		if (tRemUrls.Count <= 0)
		{
			return 0;
		}
		int num = 0;
		string text = null;
		for (int num2 = tRemUrls.Count - 1; num2 >= 0; num2--)
		{
			text = tRemUrls[num2];
			if (mtUrlKeeperMap.ContainsKey(text))
			{
				num++;
				mtUrlKeeperMap[text] = null;
				mtUrlKeeperMap.Remove(text);
			}
		}
		tRemUrls.Clear();
		return num;
	}

	private void DoClearAllStreams()
	{
		if (mtStreamMap == null || mtStreamMap.Count <= 0)
		{
			return;
		}
		COneStream cOneStream = null;
		foreach (COneStream value in mtStreamMap.Values)
		{
			BR.KillObject(value);
		}
		mtStreamMap.Clear();
	}

	private void DoClearAllUrlKeeper()
	{
		if (mtUrlKeeperMap == null || mtUrlKeeperMap.Count <= 0)
		{
			return;
		}
		using (Dictionary<string, List<UnityEngine.Object>>.ValueCollection.Enumerator enumerator = mtUrlKeeperMap.Values.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current != null && enumerator.Current.Count > 0)
				{
					enumerator.Current.Clear();
				}
			}
		}
		mtUrlKeeperMap.Clear();
	}

	private void DoRefreshUrlKeeper()
	{
		List<string> list = new List<string>();
		List<UnityEngine.Object> list2 = null;
		using (Dictionary<string, List<UnityEngine.Object>>.Enumerator enumerator = mtUrlKeeperMap.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				list2 = enumerator.Current.Value;
				if (list2 != null && list2.Count > 0)
				{
					for (int num = list2.Count - 1; num >= 0; num--)
					{
						if (!list2[num])
						{
							list2.RemoveAt(num);
						}
					}
				}
				if (list2 == null || list2.Count <= 0)
				{
					list.Add(enumerator.Current.Key);
				}
			}
		}
		_subRemUrlKeeperMap(list);
	}

	private int DoRefreshAlive()
	{
		if (mtStreamMap == null || mtStreamMap.Count <= 0)
		{
			return 0;
		}
		List<string> list = new List<string>();
		COneStream cOneStream = null;
		using (Dictionary<string, COneStream>.Enumerator enumerator = mtStreamMap.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				cOneStream = enumerator.Current.Value;
				if (!cOneStream || cOneStream.RefreshAliveBase())
				{
					list.Add(enumerator.Current.Key);
				}
			}
		}
		int num = 0;
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				cOneStream = mtStreamMap[list[i]];
				if ((bool)cOneStream)
				{
					cOneStream.ManualFreeWWW();
					BR.KillObject(cOneStream, bUseImmediate: true);
					num++;
				}
				mtStreamMap.Remove(list[i]);
			}
			list.Clear();
		}
		list = null;
		return num;
	}

	public bool AddUrlKeeper(string strUrl, UnityEngine.Object okeeper)
	{
		if (!strUrl.Contains("http://") && !strUrl.Contains("https://") && !strUrl.Contains("file:///"))
		{
			return false;
		}
		List<UnityEngine.Object> list = null;
		if (!mtUrlKeeperMap.ContainsKey(strUrl))
		{
			list = new List<UnityEngine.Object>();
			list.Add(okeeper);
			mtUrlKeeperMap.Add(strUrl, list);
		}
		else
		{
			list = mtUrlKeeperMap[strUrl];
			if (!list.Contains(okeeper))
			{
				list.Add(okeeper);
			}
		}
		return true;
	}

	public bool RemoveUrlKeeper(UnityEngine.Object oKeeper, bool bDoRefresh)
	{
		if (!oKeeper)
		{
			return false;
		}
		if (mtUrlKeeperMap == null || mtUrlKeeperMap.Count <= 0)
		{
			return false;
		}
		List<string> list = new List<string>();
		List<UnityEngine.Object> list2 = null;
		string text = null;
		using (Dictionary<string, List<UnityEngine.Object>>.Enumerator enumerator = mtUrlKeeperMap.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				text = enumerator.Current.Key;
				list2 = enumerator.Current.Value;
				if (list2.Contains(oKeeper))
				{
					list2.Remove(oKeeper);
				}
				if (list2.Count <= 0)
				{
					list.Add(text);
				}
				if (mtStreamMap.ContainsKey(text))
				{
					mtStreamMap[text].RemoveAliveBase(oKeeper);
				}
			}
		}
		if (bDoRefresh && _subRemUrlKeeperMap(list) > 0)
		{
			DoRefreshAll(bRefKeeper: false);
		}
		return true;
	}

	public bool UrlHasKeeper(string strUrl)
	{
		if (mtUrlKeeperMap == null || mtUrlKeeperMap.Count <= 0)
		{
			return false;
		}
		return mtUrlKeeperMap.ContainsKey(strUrl);
	}

	public void DoKeepOne(string strRequestName, WWW cDownload)
	{
		COneStream cOneStream = null;
		if (mtStreamMap.ContainsKey(strRequestName))
		{
			Log.Warn(strRequestName + "下載需求檔名重複(但下載檔不同)!");
			cOneStream = mtStreamMap[strRequestName];
			cOneStream.OnReplace(cDownload);
		}
		else
		{
			cOneStream = COneStream.Create(cDownload);
			mtStreamMap.Add(strRequestName, cOneStream);
		}
		if (cOneStream != null && mtUrlKeeperMap.ContainsKey(strRequestName))
		{
			cOneStream.AddAliveBase(mtUrlKeeperMap[strRequestName]);
		}
	}

	public void DoEraseOne(string strRequestName)
	{
		if (mtStreamMap.ContainsKey(strRequestName))
		{
			COneStream cOneStream = mtStreamMap[strRequestName];
			if (cOneStream != null)
			{
				BR.KillObject(cOneStream);
			}
			mtStreamMap.Remove(strRequestName);
		}
	}

	public void DoUnloadFalse(string strRequestName)
	{
		if (mtStreamMap.ContainsKey(strRequestName))
		{
			COneStream cOneStream = mtStreamMap[strRequestName];
			if (cOneStream != null)
			{
				cOneStream.ManualFreeWWW();
				BR.KillObject(cOneStream);
			}
			mtStreamMap.Remove(strRequestName);
		}
	}

	public void SetUnloadFlag(string strRequestName, bool bFlag)
	{
		if (mtStreamMap.ContainsKey(strRequestName))
		{
			COneStream cOneStream = mtStreamMap[strRequestName];
			if (cOneStream != null)
			{
				cOneStream.ManualUnloadAll = bFlag;
			}
		}
	}

	public void DoRefreshAll(bool bRefKeeper = true)
	{
		if (bRefKeeper)
		{
			DoRefreshUrlKeeper();
		}
		int num = DoRefreshAlive();
		if (BR.GDeveLog)
		{
			Debug.Log("<color=cyan>清除了" + num + "個WWW物件</color>");
		}
	}

	public bool FindTObjInStream<T>(string strObjName) where T : UnityEngine.Object
	{
		if (string.IsNullOrEmpty(strObjName))
		{
			return false;
		}
		if (mtStreamMap.Count <= 0)
		{
			return false;
		}
		bool flag = false;
		COneStream cOneStream = null;
		try
		{
			if (mtStreamMap.ContainsKey(strObjName))
			{
				cOneStream = mtStreamMap[strObjName];
				flag = cOneStream.Contains(strObjName);
			}
		}
		catch (Exception ex)
		{
			Log.Error("{0} TR: {1}", ex.Message, ex.StackTrace);
		}
		if (flag)
		{
			return flag;
		}
		try
		{
			foreach (KeyValuePair<string, COneStream> item in mtStreamMap)
			{
				cOneStream = item.Value;
				if (!cOneStream || !cOneStream.Contains(strObjName))
				{
					continue;
				}
				flag = true;
				break;
			}
		}
		catch (Exception ex2)
		{
			Log.Error("{0} TR: {1}", ex2.Message, ex2.StackTrace);
		}
		if (flag)
		{
			return flag;
		}
		try
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(strObjName);
			if (!string.Equals(fileNameWithoutExtension, strObjName))
			{
				flag = FindTObjInStream<T>(fileNameWithoutExtension);
			}
		}
		catch (Exception ex3)
		{
			Log.Error("{0} TR: {1}", ex3.Message, ex3.StackTrace);
		}
		return flag;
	}

	public T LoadTObjInStream<T>(string strObjectName, UnityEngine.Object oAliveBase = null) where T : UnityEngine.Object
	{
		if (string.IsNullOrEmpty(strObjectName))
		{
			return (T)null;
		}
		if (mtStreamMap.Count <= 0)
		{
			return (T)null;
		}
		T val = (T)null;
		COneStream cOneStream = null;
		try
		{
			if (mtStreamMap.ContainsKey(strObjectName))
			{
				cOneStream = mtStreamMap[strObjectName];
				if (cOneStream != null)
				{
					val = cOneStream.LoadTObject<T>(strObjectName, oAliveBase);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("{0} TR: {1}", ex.Message, ex.StackTrace);
		}
		if ((bool)val)
		{
			return val;
		}
		try
		{
			foreach (KeyValuePair<string, COneStream> item in mtStreamMap)
			{
				cOneStream = item.Value;
				if ((bool)cOneStream)
				{
					val = cOneStream.LoadTObject<T>(strObjectName, oAliveBase);
					if ((bool)val)
					{
						break;
					}
					cOneStream = null;
				}
			}
		}
		catch (Exception ex2)
		{
			Log.Error("{0} TR: {1}", ex2.Message, ex2.StackTrace);
		}
		if ((bool)val)
		{
			return val;
		}
		try
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(strObjectName);
			if (!string.Equals(fileNameWithoutExtension, strObjectName))
			{
				val = LoadTObjInStream<T>(fileNameWithoutExtension, oAliveBase);
			}
		}
		catch (Exception ex3)
		{
			Log.Error("{0} TR: {1}", ex3.Message, ex3.StackTrace);
		}
		return val;
	}

	public UnityEngine.Object LoadObjInStream(string strBundleName, string strObjectName, Type type, UnityEngine.Object oAliveBase = null)
	{
		if (string.IsNullOrEmpty(strObjectName))
		{
			return null;
		}
		if (mtStreamMap.Count <= 0)
		{
			return null;
		}
		UnityEngine.Object @object = null;
		COneStream cOneStream = null;
		if (!string.IsNullOrEmpty(strBundleName))
		{
			if (!mtStreamMap.ContainsKey(strBundleName))
			{
				return null;
			}
			cOneStream = mtStreamMap[strBundleName];
			if (!cOneStream)
			{
				return null;
			}
			return cOneStream.LoadObject(strObjectName, type, oAliveBase);
		}
		try
		{
			if (mtStreamMap.ContainsKey(strObjectName))
			{
				cOneStream = mtStreamMap[strObjectName];
				if (cOneStream != null)
				{
					@object = cOneStream.LoadObject(strObjectName, type, oAliveBase);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("{0} TR: {1}", ex.Message, ex.StackTrace);
		}
		if ((bool)@object)
		{
			return @object;
		}
		try
		{
			foreach (KeyValuePair<string, COneStream> item in mtStreamMap)
			{
				cOneStream = item.Value;
				if ((bool)cOneStream)
				{
					@object = cOneStream.LoadObject(strObjectName, type, oAliveBase);
					if ((bool)@object)
					{
						break;
					}
					cOneStream = null;
				}
			}
		}
		catch (Exception ex2)
		{
			Log.Error("{0} TR: {1}", ex2.Message, ex2.StackTrace);
		}
		if ((bool)@object)
		{
			return @object;
		}
		try
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(strObjectName);
			if (!string.Equals(fileNameWithoutExtension, strObjectName))
			{
				@object = LoadObjInStream(strBundleName, fileNameWithoutExtension, type, oAliveBase);
			}
		}
		catch (Exception ex3)
		{
			Log.Error("{0} TR: {1}", ex3.Message, ex3.StackTrace);
		}
		return @object;
	}

	public WWW GetDownloadedWWW(string strInputName)
	{
		if (string.IsNullOrEmpty(strInputName))
		{
			return null;
		}
		if (mtStreamMap == null || mtStreamMap.Count <= 0)
		{
			return null;
		}
		if (!mtStreamMap.ContainsKey(strInputName))
		{
			return null;
		}
		return mtStreamMap[strInputName].WholeWWW;
	}

	public bool FindDownloadedWWW(string strInputName)
	{
		if (string.IsNullOrEmpty(strInputName))
		{
			return false;
		}
		if (mtStreamMap == null || mtStreamMap.Count <= 0)
		{
			return false;
		}
		return mtStreamMap.ContainsKey(strInputName);
	}

	public AssetBundle GetDownloadedBundle(string strInputName, UnityEngine.Object oAliveBase)
	{
		if (string.IsNullOrEmpty(strInputName))
		{
			return null;
		}
		if (mtStreamMap == null || mtStreamMap.Count <= 0)
		{
			return null;
		}
		if (!mtStreamMap.ContainsKey(strInputName))
		{
			return null;
		}
		COneStream cOneStream = mtStreamMap[strInputName];
		if (!cOneStream)
		{
			return null;
		}
		return cOneStream.GetBundle(oAliveBase);
	}

	public AudioClip GetAudioClip(string strAudioClipName, UnityEngine.Object oAliveBase)
	{
		return LoadTObjInStream<AudioClip>(strAudioClipName, oAliveBase);
	}

	public Texture GetTexture(string strTextureName, UnityEngine.Object oAliveBase)
	{
		return LoadTObjInStream<Texture>(strTextureName, oAliveBase);
	}

	public GameObject GetPrefabObj(string strPrefabName, UnityEngine.Object oAliveBase)
	{
		return LoadTObjInStream<GameObject>(strPrefabName, oAliveBase);
	}
}
