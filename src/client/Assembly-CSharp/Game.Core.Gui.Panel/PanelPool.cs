using System;
using System.Collections.Generic;
using TitanUtil;
using UnityEngine;

namespace Game.Core.Gui.Panel
{
	public class PanelPool
	{
		private Dictionary<string, PanelRes> _panelCache;

		public PanelPool()
		{
			_panelCache = new Dictionary<string, PanelRes>();
		}

		public void Push(string panelName, PanelRes panel)
		{
			try
			{
				if (!_panelCache.ContainsKey(panelName))
				{
					_panelCache.Add(panelName, panel);
				}
			}
			catch (Exception ex)
			{
				Log.Error("Err Msg: {0}, panel name:{1}", ex.Message, panelName);
			}
		}

		public PanelBase GetPanel(Type type)
		{
			foreach (PanelRes value in _panelCache.Values)
			{
				PanelBase basePanel = value.basePanel;
				if (basePanel != null && basePanel.GetType() == type)
				{
					return basePanel;
				}
			}
			return null;
		}

		public PanelBase GetPanel(string panelName)
		{
			if (string.IsNullOrEmpty(panelName))
			{
				throw new PanelException(16);
			}
			PanelRes panelRes = GetPanelRes(panelName);
			return (!(panelRes == null)) ? panelRes.basePanel : null;
		}

		public PanelRes GetPanelRes(string panelName)
		{
			if (string.IsNullOrEmpty(panelName))
			{
				throw new PanelException(16);
			}
			return (!HasPanel(panelName)) ? null : _panelCache[panelName];
		}

		public bool HasPanel(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new PanelException(16);
			}
			return _panelCache.ContainsKey(name);
		}

		public void RemovePanel(string panelName)
		{
			if (HasPanel(panelName))
			{
				PanelRes panelRes = GetPanelRes(panelName);
				if (panelRes != null)
				{
					BR.KillObject(panelRes.gameObject);
				}
				_panelCache[panelName] = null;
				_panelCache.Remove(panelName);
			}
		}

		public void RemoveAllPanel()
		{
			using (Dictionary<string, PanelRes>.ValueCollection.Enumerator enumerator = _panelCache.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if ((bool)enumerator.Current && (bool)enumerator.Current.gameObject)
					{
						UnityEngine.Object.Destroy(enumerator.Current.gameObject);
					}
				}
			}
			_panelCache.Clear();
		}
	}
}
