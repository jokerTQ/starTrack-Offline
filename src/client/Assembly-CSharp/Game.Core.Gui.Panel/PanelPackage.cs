using System;
using System.Collections.Generic;
using Game.Core.Gui.Panel.Tool;

namespace Game.Core.Gui.Panel
{
	public class PanelPackage : IPanelInfoPrinter
	{
		private IList<PanelStorageGroup> _groups;

		public PanelPackage()
		{
			_groups = new List<PanelStorageGroup>();
		}

		public int GetTotalSetion()
		{
			return _groups.Count;
		}

		public void AddEventListener(int type, Action<PanelGroupEvent> cb)
		{
			if (_groups != null)
			{
				for (int i = 0; i < _groups.Count; i++)
				{
					_groups[i].Dispatcher.AddNotExistListener(type, cb);
				}
			}
		}

		public void RemoveEventListener(int type, Action<PanelGroupEvent> cb)
		{
			if (_groups != null)
			{
				for (int i = 0; i < _groups.Count; i++)
				{
					_groups[i].Dispatcher.RemoveExistListener(type, cb);
				}
			}
		}

		public void AddStorage(PanelStorageGroup storage)
		{
			_groups.Add(storage);
		}

		public PanelStorageGroup GetStorage(int idx)
		{
			if (idx >= _groups.Count)
			{
				throw new PanelException(4, idx, _groups.Count);
			}
			return _groups[idx];
		}

		public int FindPanelGroup(string panelName)
		{
			for (int i = 0; i < _groups.Count; i++)
			{
				PanelStorageGroup panelStorageGroup = _groups[i];
				if (panelStorageGroup.CheckPanelExistInLayer(panelName))
				{
					return panelStorageGroup.GroupId;
				}
			}
			return -1;
		}

		public PanelStorageGroup GetStorageByPanel(PanelRes panel)
		{
			return GetStorageByPanel(panel.name);
		}

		public PanelStorageGroup GetStorageByPanel(string panelName)
		{
			if (string.IsNullOrEmpty(panelName))
			{
				return null;
			}
			for (int i = 0; i < _groups.Count; i++)
			{
				PanelStorageGroup panelStorageGroup = _groups[i];
				if (panelStorageGroup.CheckPanelExistInLayer(panelName))
				{
					return panelStorageGroup;
				}
			}
			return null;
		}

		public string GetTopPanelName(int group)
		{
			if (_groups[group] != null)
			{
				return _groups[group].GetTopPanelName();
			}
			return null;
		}

		public void UpdateGroupDepth(int group = 1)
		{
			if (group >= 1)
			{
				int count = _groups.Count;
				for (int i = group; i < count; i++)
				{
					PanelStorageGroup panelStorageGroup = _groups[group];
					PanelStorageGroup panelStorageGroup2 = _groups[group - 1];
					panelStorageGroup.SetBeginDepth(panelStorageGroup2.GetGroupMaxDepth());
				}
			}
		}

		public void Print(string title, params object[] args)
		{
			for (int i = 0; i < _groups.Count; i++)
			{
				_groups[i].Printer.Print($"{title} Group: {i}");
			}
		}
	}
}
