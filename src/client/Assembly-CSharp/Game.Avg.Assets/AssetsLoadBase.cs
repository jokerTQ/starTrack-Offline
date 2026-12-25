using System;
using System.Collections.Generic;
using Game.Avg.Event;
using Game.Core.Design;
using Game.Core.Event;
using Game.Design;
using Game.Res;
using TitanUtil;

namespace Game.Avg.Assets
{
	public class AssetsLoadBase : IDisposable
	{
		public delegate void CBLoaded(object obj, object[] args);

		protected const int C_ReTryLimit = 2;

		protected object[] _initParams;

		protected Dictionary<string, int> _counter = new Dictionary<string, int>();

		protected bool _preloadable = true;

		protected ResAgent _resAgent;

		private EventDispatcher<AssetsBaseEvent> _event;

		public EventDispatcher<AssetsBaseEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<AssetsBaseEvent>();
				}
				return _event;
			}
		}

		public AssetsLoadBase(int[] ids, IDesignRTForm tbl, string nameProperty, params object[] args)
		{
			if (ids == null)
			{
				return;
			}
			_initParams = args;
			if (_initParams.Length > 2)
			{
				int[] array = (int[])_initParams[0];
				R_DesignAvgFaceForm tbl2 = (R_DesignAvgFaceForm)_initParams[1];
				AvgTemplate asset = (AvgTemplate)(int)_initParams[2];
				for (int i = 0; i < ids.Length; i++)
				{
					string text = ids[i] + "_" + array[i];
					if (!_counter.ContainsKey(text) && OnInit(text, ids[i], array[i], asset, tbl, tbl2))
					{
						_counter.Add(text, 0);
					}
				}
			}
			else
			{
				for (int j = 0; j < ids.Length; j++)
				{
					string text2 = ids[j].ToString();
					if (!_counter.ContainsKey(text2))
					{
						if (!OnInit(text2, ids[j], tbl, nameProperty))
						{
							continue;
						}
						_counter.Add(text2, 0);
					}
					_counter[text2] += 1;
				}
			}
			_resAgent = _initParams[_initParams.Length - 1] as ResAgent;
		}

		public virtual void Dispose()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			_initParams = null;
			if (_counter != null && _counter.Count > 0)
			{
				_counter.Clear();
			}
			_counter = null;
			_resAgent = null;
		}

		public void PreLoad()
		{
			if (!_preloadable)
			{
				return;
			}
			foreach (string key in _counter.Keys)
			{
				BeginLoad(key);
			}
		}

		public void Load(int id, params object[] args)
		{
			string rowKey = GetRowKey(id);
			BeginLoad(rowKey, args);
		}

		public int GetCount()
		{
			return _counter.Count;
		}

		public object GetAsset(int id)
		{
			string rowKey = GetRowKey(id);
			return OnGetAsset(rowKey);
		}

		public object GetAsset(int id, int expression)
		{
			string rowKey = id + "_" + expression;
			return OnGetAsset(rowKey);
		}

		protected virtual bool OnInit(string rowKey, int id, IDesignRTForm tbl, string nameProperty)
		{
			Log.Error("not yet implemented");
			return false;
		}

		protected virtual bool OnInit(string rowKey, int charId, int expressionId, AvgTemplate asset, IDesignRTForm tbl, IDesignRTForm tbl2)
		{
			Log.Error("not yet implemented");
			return false;
		}

		protected virtual void OnLoad(string rowKey)
		{
			Log.Error("not yet implemented");
		}

		protected virtual void OnUnload(string rowKey)
		{
		}

		protected virtual object OnGetAsset(string rowKey)
		{
			return null;
		}

		protected string GetRowKey(int id)
		{
			return id.ToString();
		}

		protected string GetDesignDataProperty(IDesignRTRow designData, string propertyName)
		{
			string result = null;
			if (designData != null)
			{
				result = designData.GetType().GetProperty(propertyName).GetGetMethod()
					.Invoke(designData, null)
					.ToString();
			}
			return result;
		}

		private void BeginLoad(string rowKey, params object[] args)
		{
			if (!_counter.ContainsKey(rowKey))
			{
				Log.Error("key{0} not exist", rowKey);
			}
			else
			{
				OnLoad(rowKey);
			}
		}
	}
}
