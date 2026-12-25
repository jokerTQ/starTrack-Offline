using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Gui.Panel
{
	public abstract class PanelRes : MonoBehaviour
	{
		public delegate void layerEventHandler();

		[NonSerialized]
		private List<layerEventHandler> layerEvents = new List<layerEventHandler>();

		[NonSerialized]
		private PanelBase _panel;

		[NonSerialized]
		private int _layer;

		[NonSerialized]
		private int _maxDepth = -10;

		[NonSerialized]
		private int _depthOffset;

		[NonSerialized]
		private int _group;

		[NonSerialized]
		private int _priority = -1;

		public int MaxDepth
		{
			get
			{
				if (_maxDepth == -10)
				{
					_maxDepth = PanelTool.GetPanelMaxDepth(basePanel);
				}
				return _maxDepth;
			}
		}

		public int Layer => _layer;

		public int Priority
		{
			get
			{
				if (_priority < 0)
				{
					NormalizePriority();
				}
				return _priority;
			}
		}

		public PanelBase basePanel
		{
			get
			{
				if (_panel == null)
				{
					_panel = base.gameObject.GetComponent<PanelBase>();
				}
				return _panel;
			}
		}

		public int DepthOffset => _depthOffset;

		public int Group => _group;

		public void NormalizePriority()
		{
			_priority = _layer;
		}

		public int GetNowMaxDepth()
		{
			return MaxDepth;
		}

		public void AdjustDepth(int offset)
		{
			int num = -_depthOffset + offset;
			if (num != 0)
			{
				_depthOffset = offset;
				NGUITools.AdjustDepth(base.gameObject, num);
				_maxDepth = PanelTool.GetPanelMaxDepth(basePanel);
				if ((bool)BR.GPanelMgr)
				{
					BR.GPanelMgr.UpdateCommObjDepth(basePanel);
				}
			}
		}

		public void ResetPanelLayer()
		{
			NGUITools.AdjustDepth(base.gameObject, -_depthOffset);
			_maxDepth = PanelTool.GetPanelMaxDepth(basePanel);
			_layer = 0;
			_depthOffset = 0;
			_group = 0;
		}

		public void SetGroup(int group)
		{
			_group = group;
		}

		public void SetPanelLayer(int layer)
		{
			_layer = layer;
			if (_priority < 0)
			{
				NormalizePriority();
			}
		}

		public void SetPriority(int priority)
		{
			_priority = priority;
		}

		protected virtual void Awake()
		{
			AdjustMinDepth();
		}

		protected virtual void OnDestroy()
		{
			_panel = null;
			ResetPanelLayer();
		}

		private void AdjustMinDepth()
		{
			int panelMinDepth = PanelTool.GetPanelMinDepth(basePanel);
			if (panelMinDepth < 0)
			{
				int adjustment = -panelMinDepth;
				NGUITools.AdjustDepth(base.gameObject, adjustment);
			}
		}
	}
}
