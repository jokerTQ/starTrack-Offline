using System;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Core.Gui.Panel;
using Game.Scene;
using Game.Scene.Init.Initiator;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelServerSelect : PanelBase
	{
		[SerializeField]
		private UILabel mTitle;

		[SerializeField]
		private ServerButton mNowSelect;

		[SerializeField]
		private UIButton mBtnNowServer;

		[SerializeField]
		private GameObject mButtonRes;

		[SerializeField]
		private UICustomGrid mGrid;

		[SerializeField]
		private UICustomScrollView mScrollView;

		[SerializeField]
		private GameObject mMask;

		private bool isReady;

		private Action CallbackFunc;

		private GameServer[] mServerList;

		protected override void OnPanelAwake()
		{
			mGrid.onDragChangeItem = onGridDragChange;
			ConfigLogin config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigLogin>();
			mServerList = config.AllGameServers;
			if ((bool)mMask)
			{
				UIEventListener.Get(mMask).onClick = OnMaskClick;
			}
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			EventDelegate.Add(mBtnNowServer.onClick, onClick_NowServer);
		}

		protected override void OnPanelDisable()
		{
			EventDelegate.Remove(mBtnNowServer.onClick, onClick_NowServer);
		}

		protected override void OnPanelDestroy()
		{
		}

		private void onClick_NowServer()
		{
			BR.GCorePanelMgr.ClosePanel("panel_server_select");
		}

		private void onClick_Server(GameObject go)
		{
			ServerButton component = go.GetComponent<ServerButton>();
			if (!(component == null))
			{
				PanelLogin panel = BR.GCorePanelMgr.GetPanel<PanelLogin>();
				if ((bool)panel)
				{
					panel.ShowMask(active: true);
				}
				NetworkInitiator.ManualChangeSelectedServerID(component.ServerID, OnChangeSelectSuccess);
			}
		}

		private void OnChangeSelectSuccess()
		{
			if (CallbackFunc != null)
			{
				CallbackFunc();
			}
			BR.GCorePanelMgr.RemovePanel("panel_server_select");
			PanelLogin panel = BR.GCorePanelMgr.GetPanel<PanelLogin>();
			if ((bool)panel)
			{
				panel.ShowMask(active: false);
			}
			SceneLogin curScene = BR.GSceneMgr.GetCurScene<SceneLogin>();
			if ((bool)curScene)
			{
				curScene.OnSelectedServerChanged();
			}
		}

		private bool onGridDragChange(int idx, UICustomScrollViewItem scrollViewItem)
		{
			if (mServerList == null || mServerList.Length == 0)
			{
				return false;
			}
			if (idx < 0 || idx >= mServerList.Length)
			{
				return false;
			}
			ServerButton component = scrollViewItem.gameObject.GetComponent<ServerButton>();
			if (component == null)
			{
				return false;
			}
			component.SetData(mServerList[idx].Id, mServerList[idx].Name);
			return true;
		}

		private void scrollViewInit()
		{
			ServerButton component = mButtonRes.GetComponent<ServerButton>();
			if (component == null)
			{
				component = mButtonRes.AddComponent<ServerButton>();
			}
			mScrollView.CreateContentList(mServerList.Length, mButtonRes, delegate(ServerButton obj, int idx)
			{
				obj.Init(mServerList[idx].Id, mServerList[idx].Name);
				UIEventListener.Get(obj.gameObject).onClick = onClick_Server;
			});
			mScrollView.ResetPosition();
			mGrid.Reposition();
		}

		public void Init(Action callback)
		{
			CallbackFunc = callback;
			GameServer prefsLastSelectedServer = ConfigLogin.Instance.GetPrefsLastSelectedServer();
			if (prefsLastSelectedServer != null)
			{
				mNowSelect.SetData(prefsLastSelectedServer.Id, prefsLastSelectedServer.Name);
			}
			scrollViewInit();
		}

		private void OnMaskClick(GameObject go)
		{
			BR.GCorePanelMgr.ClosePanel("panel_server_select");
		}
	}
}
