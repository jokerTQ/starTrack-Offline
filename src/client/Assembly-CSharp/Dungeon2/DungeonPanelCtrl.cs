using Game.Gui.Component.Common.FloatingText;
using Game.Gui.Panel;
using Game.Player.Dungeon;

namespace Dungeon2
{
	public class DungeonPanelCtrl
	{
		private PanelDungeonColleciton _panelDungeonCollection;

		private PanelDungeon _mainPanel;

		private PanelDungeonComplete _panelDungeonComplete;

		public void AddCollection(IDungeonInteract followTarget)
		{
			InitCollection();
			_panelDungeonCollection.AddCollection(followTarget);
		}

		public void EnableCollection(string uid)
		{
			InitCollection();
			_panelDungeonCollection.EnableCollection(uid);
		}

		public void DisableCollection(string uid)
		{
			InitCollection();
			_panelDungeonCollection.DisableCollection(uid);
		}

		public void Release()
		{
			RemoveAllListener();
			if (_panelDungeonCollection != null)
			{
				_panelDungeonCollection.Release();
				_panelDungeonCollection = null;
				BR.GCorePanelMgr.RemovePanel("panel_dungeon_collection");
			}
			if (_mainPanel != null)
			{
				_mainPanel.Release();
				_mainPanel = null;
				BR.GCorePanelMgr.RemovePanel("panel_dungeon");
			}
			if (_panelDungeonComplete != null)
			{
				_panelDungeonComplete = null;
				BR.GCorePanelMgr.RemovePanel("panel_dungeon_complete");
			}
		}

		public bool CheckMainPanelExist()
		{
			return _mainPanel != null;
		}

		private void InitCollection()
		{
			if (_panelDungeonCollection == null)
			{
				_panelDungeonCollection = BR.GCorePanelMgr.GetPanel<PanelDungeonColleciton>("panel_dungeon_collection");
			}
		}

		public void SetData()
		{
			if (_mainPanel == null)
			{
				_mainPanel = BR.GCorePanelMgr.GetPanel<PanelDungeon>("panel_dungeon");
				if (_mainPanel != null)
				{
					_mainPanel.SetData(null);
					AddAllListener();
					OnGameStart();
				}
			}
		}

		public void UpdateMainPanelUI()
		{
			if (_mainPanel != null)
			{
				_mainPanel.UpdateDungeonMobCount(null);
			}
		}

		public void GetCompeletePanel()
		{
			_panelDungeonComplete = BR.GCorePanelMgr.GetPanel<PanelDungeonComplete>("panel_dungeon_complete");
		}

		public void OnGameStart()
		{
			if (_mainPanel != null)
			{
				_mainPanel.OnGameStart();
			}
		}

		public void AddInstantLog(DungeonMessageLog log)
		{
			if (_mainPanel != null)
			{
				_mainPanel.AddInstantLog(log);
			}
		}

		public void ShowAllPanel()
		{
			if (_mainPanel != null)
			{
				_mainPanel.Show();
			}
		}

		public void HideAllPanel()
		{
			if (_mainPanel != null)
			{
				_mainPanel.Hide();
			}
		}

		public void ShowFTMessage(FTData ft)
		{
			if (_mainPanel != null)
			{
				_mainPanel.ShowFTMessage(ft);
			}
		}

		public void ShowSettingPanel(bool show)
		{
			if (_mainPanel != null)
			{
				_mainPanel.ShowSettingPanel(show);
			}
		}

		public void AddAllListener()
		{
			_mainPanel.AddAllListener();
		}

		public void RemoveAllListener()
		{
			_mainPanel.RemoveAllListener();
		}
	}
}
