using System;
using System.Collections.Generic;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Core.Asset
{
	public sealed class AssetRefCache
	{
		public class AssetRefCacheInfo
		{
			private string _Uri;

			private UnityEngine.Object _Obj;

			private bool _fromWWW;

			public string Uri => _Uri;

			public object Obj => _Obj;

			public AssetRefCacheInfo(string uri, UnityEngine.Object obj, bool bFromWWW)
			{
				_Uri = uri;
				_Obj = obj;
				_fromWWW = bFromWWW;
			}

			internal void ReleaseObj()
			{
				if ((bool)_Obj)
				{
					if (!_fromWWW)
					{
						if (!(_Obj is GameObject))
						{
							Resources.UnloadAsset(_Obj);
						}
					}
					else if (_Obj is GameObject)
					{
						UnityEngine.Object.DestroyImmediate(_Obj as GameObject, allowDestroyingAssets: true);
					}
					else if (_Obj is Component && (bool)(_Obj as Component).gameObject)
					{
						UnityEngine.Object.DestroyImmediate((_Obj as Component).gameObject, allowDestroyingAssets: true);
					}
				}
				_Obj = null;
			}

			private void LogRefCount(string fmt, params object[] args)
			{
			}
		}

		private Dictionary<string, AssetRefCacheInfo> _cacheMap;

		private Dictionary<string, int> _mtRefCount;

		public Action<object> OnClear { get; set; }

		public int TotalCount => _cacheMap.Count;

		public AssetRefCache()
		{
			_cacheMap = new Dictionary<string, AssetRefCacheInfo>();
			_mtRefCount = new Dictionary<string, int>();
		}

		public int GetRefCount(string strUri)
		{
			int value = 0;
			if (!_mtRefCount.TryGetValue(strUri, out value))
			{
				return 0;
			}
			return value;
		}

		public bool Has(string uri)
		{
			if (string.IsNullOrEmpty(uri))
			{
				return false;
			}
			if (_cacheMap == null || _cacheMap.Count <= 0)
			{
				return false;
			}
			return _cacheMap.ContainsKey(uri);
		}

		public object Get(string uri)
		{
			if (!_cacheMap.TryGetValue(uri, out var value))
			{
				return null;
			}
			return value.Obj;
		}

		public void Cache(string uri, UnityEngine.Object obj, bool bFromWWW)
		{
			if (!(obj == null))
			{
				_cacheMap[uri] = new AssetRefCacheInfo(uri, obj, bFromWWW);
				if (!_mtRefCount.ContainsKey(uri))
				{
					_mtRefCount[uri] = 0;
				}
				else if (_mtRefCount[uri] > 0)
				{
					Debug.LogWarning(uri + " ref count not 0 on cache ?", obj);
				}
			}
		}

		public void Uncache(string uri)
		{
			if (Has(uri))
			{
				DoUNCACHE(uri);
			}
		}

		private void DoUNCACHE(string strUri)
		{
			if (_cacheMap.TryGetValue(strUri, out var value))
			{
				value.ReleaseObj();
				_cacheMap.Remove(strUri);
				_mtRefCount.Remove(strUri);
			}
		}

		public void Clear(bool clearAll = false)
		{
			if (_cacheMap == null || _cacheMap.Count <= 0)
			{
				return;
			}
			List<string> list = new List<string>();
			string text = null;
			using (Dictionary<string, AssetRefCacheInfo>.Enumerator enumerator = _cacheMap.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (clearAll || GetRefCount(enumerator.Current.Key) <= 0)
					{
						text = enumerator.Current.Key;
						if (!list.Contains(text))
						{
							list.Add(text);
						}
					}
				}
			}
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					AssetRefCacheInfo assetRefCacheInfo = _cacheMap[list[i]];
					OnClear.SafeInvoke(assetRefCacheInfo.Obj);
					DoUNCACHE(list[i]);
				}
			}
		}

		public void IncreaseRefCount(string uri)
		{
			if (_mtRefCount.ContainsKey(uri))
			{
				Dictionary<string, int> mtRefCount;
				Dictionary<string, int> dictionary = (mtRefCount = _mtRefCount);
				string key;
				string key2 = (key = uri);
				int num = mtRefCount[key];
				dictionary[key2] = num + 1;
			}
		}

		public void DecreaseRefCount(string uri)
		{
			if (_mtRefCount.ContainsKey(uri) && _mtRefCount[uri] > 0)
			{
				Dictionary<string, int> mtRefCount;
				Dictionary<string, int> dictionary = (mtRefCount = _mtRefCount);
				string key;
				string key2 = (key = uri);
				int num = mtRefCount[key];
				dictionary[key2] = num - 1;
			}
		}
	}
}
