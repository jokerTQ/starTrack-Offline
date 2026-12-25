using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Res
{
	public class ResAgentPool
	{
		private Dictionary<string, Object> _cacheNary;

		public ResAgentPool()
		{
			_cacheNary = new Dictionary<string, Object>();
		}

		public void Cache(string uid, Object obj)
		{
			if (!_cacheNary.ContainsKey(uid))
			{
				_cacheNary.Add(uid, obj);
			}
		}

		public void Uncache(string uid)
		{
			Object value = null;
			if (_cacheNary.TryGetValue(uid, out value))
			{
				if ((bool)value)
				{
					Object.Destroy(value);
				}
				_cacheNary.Remove(uid);
			}
		}

		public void UncacheAll()
		{
			foreach (KeyValuePair<string, Object> item in _cacheNary)
			{
				Object.Destroy(item.Value);
			}
			_cacheNary.Clear();
		}

		public bool Has(string uid)
		{
			return _cacheNary.ContainsKey(uid);
		}

		public bool Get(string uid, out Object oRet)
		{
			oRet = null;
			if (!_cacheNary.TryGetValue(uid, out oRet))
			{
				return false;
			}
			return true;
		}
	}
}
