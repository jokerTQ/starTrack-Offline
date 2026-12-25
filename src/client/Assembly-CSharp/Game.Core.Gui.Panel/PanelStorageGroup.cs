using System.Collections.Generic;
using Game.Core.Event;
using Game.Core.Gui.Panel.Tool;

namespace Game.Core.Gui.Panel
{
	public class PanelStorageGroup
	{
		private EventDispatcher<PanelGroupEvent> _dispatcher;

		private List<string> _resLayers = new List<string>();

		private Dictionary<string, PanelRes> _activeRes = new Dictionary<string, PanelRes>();

		private List<int> _priorityList = new List<int>();

		private int _groupId;

		private int _maxLayer = -1;

		private int _beginDepth;

		private IPanelInfoPrinter _listPrinter;

		public int MaxLayer => _maxLayer;

		public int BeginDepth => _beginDepth;

		public int GroupId => _groupId;

		public EventDispatcher<PanelGroupEvent> Dispatcher
		{
			get
			{
				if (_dispatcher == null)
				{
					_dispatcher = new EventDispatcher<PanelGroupEvent>();
				}
				return _dispatcher;
			}
		}

		public IPanelInfoPrinter Printer
		{
			get
			{
				if (_listPrinter == null)
				{
					_listPrinter = new GroupPrinter(this);
				}
				return _listPrinter;
			}
		}

		public PanelStorageGroup(int groupId)
		{
			_groupId = groupId;
		}

		~PanelStorageGroup()
		{
			if (_dispatcher != null)
			{
				_dispatcher.Dispose();
			}
			_dispatcher = null;
		}

		public void ActivePanel(PanelRes panel, int layer)
		{
			int num = AdjustLayer(panel.name, layer);
			if ((num <= _maxLayer || !(GetPanelName(_maxLayer) == panel.name)) && (panel.Layer != num || !(GetPanelName(num) == panel.name)))
			{
				SetPanelPriority(panel, layer, num);
				SetPanel(panel, num);
				panel.gameObject.SetGoActive(bActive: true);
				Dispatcher.Dispatch(1, new PanelGroupEvent(_groupId, panel));
				PanelManager.Dispatch(3, new PanelEvent(panel.name));
			}
		}

		public void SetBeginDepth(int previousDepth)
		{
			int num = previousDepth + 1;
			if (num != _beginDepth)
			{
				_beginDepth = num;
				UpdateAllPanel();
			}
		}

		public void ClosePanel(string panelName)
		{
			int panelIndex = GetPanelIndex(panelName);
			if (panelIndex == -1)
			{
				throw new PanelException(2, panelName);
			}
			ClosePanel(panelIndex);
		}

		public void ClosePanel(int layer)
		{
			if (layer >= 0)
			{
				DisablePanel(layer);
				ShiftOutPanel(layer);
			}
		}

		public void DestroyAllPanel()
		{
			CloseAllPanel();
			_activeRes.Clear();
		}

		public void NormalizePriority()
		{
			foreach (PanelRes value in _activeRes.Values)
			{
				value.NormalizePriority();
			}
		}

		public void CloseAllPanel()
		{
			int layerTotal = GetLayerTotal();
			for (int i = 0; i < layerTotal; i++)
			{
				PanelRes res = GetRes(i);
				if ((bool)res && (bool)res.gameObject)
				{
					res.gameObject.SetGoActive(bActive: false);
				}
			}
			ClearLayers();
			UpdateMaxLayer();
		}

		public string GetPanelName(int layer)
		{
			if (layer < 0 || layer >= _resLayers.Count)
			{
				return string.Empty;
			}
			return _resLayers[layer];
		}

		public int GetPanelIndex(string panelName)
		{
			return _resLayers.IndexOf(panelName);
		}

		public int GetGroupMaxDepth()
		{
			if (_maxLayer < 0)
			{
				return 0;
			}
			return GetRes(_maxLayer).MaxDepth;
		}

		public List<string> GetActivePanelNames()
		{
			return new List<string>(_resLayers);
		}

		public int GetLayerTotal()
		{
			return _resLayers.Count;
		}

		public bool CheckPanelExistInLayer(string name)
		{
			return _resLayers.Contains(name);
		}

		public PanelRes GetRes(string panelName)
		{
			PanelRes value = null;
			if (!_activeRes.TryGetValue(panelName, out value))
			{
				return null;
			}
			return value;
		}

		public PanelRes GetRes(int layer)
		{
			if (layer < 0 || layer >= _resLayers.Count)
			{
				throw new PanelException(3, layer, MaxLayer, "line. 126");
			}
			string panelName = _resLayers[layer];
			return GetRes(panelName);
		}

		public string GetTopPanelName()
		{
			int num = _resLayers.Count - 1;
			if (num >= 0)
			{
				return _resLayers[num];
			}
			return null;
		}

		public void RemoveRes(string panelName)
		{
			PanelRes value = null;
			if (_activeRes.TryGetValue(panelName, out value))
			{
				value.ResetPanelLayer();
				_activeRes.Remove(panelName);
			}
		}

		public void DestroyPanel(PanelRes panel)
		{
			DestroyPanel(panel.name);
		}

		public void DestroyPanel(string panelName)
		{
			ClosePanel(panelName);
			RemoveRes(panelName);
		}

		private void SetPanelPriority(PanelRes panel, int layer, int adjustedLayer)
		{
			int priority = layer;
			if (layer < 0 && _maxLayer >= 0 && adjustedLayer > _maxLayer)
			{
				priority = _priorityList[_maxLayer] + 1;
			}
			panel.SetPriority(priority);
		}

		private void UpdateMaxLayer()
		{
			_maxLayer = _resLayers.Count - 1;
		}

		private void ClearLayers()
		{
			_resLayers.Clear();
			_priorityList.Clear();
		}

		private void DisablePanel(int layer)
		{
			if (layer > MaxLayer)
			{
				throw new PanelException(3, layer, MaxLayer, "line.144");
			}
			PanelRes res = GetRes(layer);
			if (res == null)
			{
				throw new PanelException(1, $"layer = {layer}");
			}
			if (res.basePanel.IsActive)
			{
				res.basePanel.SetActive(active: false);
			}
		}

		private void PushPanel(int layer, PanelRes res)
		{
			string name = res.name;
			if (CheckPanelExistInLayer(name))
			{
				int num = _resLayers.IndexOf(name);
				if (num == layer)
				{
					return;
				}
				_resLayers.RemoveAt(num);
				_priorityList.RemoveAt(num);
			}
			if (layer >= _resLayers.Count)
			{
				_resLayers.Add(name);
				_priorityList.Add(res.Priority);
			}
			else
			{
				_resLayers.Insert(layer, name);
				_priorityList.Insert(layer, res.Priority);
			}
			UpdateMaxLayer();
		}

		private void RemovePanelFromList(int layer)
		{
			_resLayers.RemoveAt(layer);
			_priorityList.RemoveAt(layer);
			UpdateMaxLayer();
		}

		private int GetNextLayerIndex()
		{
			int num = MaxLayer + 1;
			return (MaxLayer >= 0) ? num : 0;
		}

		private int AdjustLayer(string panelName, int layer)
		{
			int num = layer;
			if (num < 0 || MaxLayer < 0 || layer >= _priorityList[MaxLayer])
			{
				return PanelTool.AdjustLayerIndex(layer, GetNextLayerIndex());
			}
			List<int> list = new List<int>(_priorityList);
			if (CheckPanelExistInLayer(panelName))
			{
				int index = _resLayers.IndexOf(panelName);
				list.RemoveAt(index);
			}
			int count = list.Count;
			int result = 0;
			for (int i = 0; i < count; i++)
			{
				int num2 = list[i];
				result = i;
				if (layer < num2)
				{
					break;
				}
			}
			return result;
		}

		private void SetPanel(PanelRes panel)
		{
			int nextLayerIndex = GetNextLayerIndex();
			SetPanel(panel, nextLayerIndex);
		}

		private void SetPanel(PanelRes panel, int layer)
		{
			int num = layer;
			if (CheckPanelExistInLayer(panel.name))
			{
				int panelIndex = GetPanelIndex(panel.name);
				ShiftOutPanel(panelIndex);
				num = ((layer < 0 || layer > MaxLayer) ? GetNextLayerIndex() : layer);
			}
			UpdatePanel(panel, num);
			int num2 = num + 1;
			if (num2 <= MaxLayer)
			{
				UpdateAllPanel(num2);
			}
			UpdateMaxLayer();
		}

		private void UpdatePanel(PanelRes panelRes, int layer)
		{
			CaculatePanelDepth(panelRes, layer);
			panelRes.SetPanelLayer(layer);
			panelRes.SetGroup(_groupId);
			AssignRes(panelRes);
			PushPanel(layer, panelRes);
			UpdateMaxLayer();
		}

		private void CaculatePanelDepth(PanelRes panelRes, int layer)
		{
			int num = 0;
			int layer2 = ((layer > 0) ? (layer - 1) : 0);
			if (layer > 0)
			{
				PanelRes res = GetRes(layer2);
				num = res.GetNowMaxDepth();
				num++;
			}
			else
			{
				num = BeginDepth;
			}
			if ((bool)panelRes)
			{
				panelRes.AdjustDepth(num);
			}
		}

		private void UpdateAllPanel(int layer = 0)
		{
			int maxLayer = MaxLayer;
			for (int i = layer; i <= maxLayer; i++)
			{
				PanelRes res = GetRes(i);
				UpdatePanel(res, i);
			}
		}

		private void AssignRes(PanelRes panelRes)
		{
			if (!_activeRes.ContainsKey(panelRes.name))
			{
				_activeRes.Add(panelRes.name, panelRes);
			}
			else if (_activeRes[panelRes.name] == null)
			{
				_activeRes[panelRes.name] = panelRes;
			}
		}

		private void ShiftOutPanel(string panelName)
		{
			int panelIndex = GetPanelIndex(panelName);
			ShiftOutPanel(panelIndex);
		}

		private void ShiftOutPanel(int layer)
		{
			if (layer < GetLayerTotal())
			{
				RemovePanelFromList(layer);
				UpdateAllPanel(layer);
			}
			UpdateMaxLayer();
		}
	}
}
