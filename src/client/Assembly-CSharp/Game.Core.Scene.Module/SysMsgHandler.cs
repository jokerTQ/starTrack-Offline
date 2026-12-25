using System;
using System.Collections.Generic;
using Defines;
using Game.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using UnityEngine;

namespace Game.Core.Scene.Module
{
	public class SysMsgHandler
	{
		private PanelSysMsg _panel;

		private Queue<QueryData> _msgQueue;

		public PanelSysMsg Panel
		{
			get
			{
				if (_panel == null)
				{
					InitPanel();
				}
				return _panel;
			}
		}

		public SysMsgHandler()
		{
			_msgQueue = new Queue<QueryData>();
		}

		public void ShowAutoCloseMsg(int contentID, float time, Action<UnitSettingOption[]> cb, UnitSettingOption[] contentArgs)
		{
			if (BR.GDeveLog)
			{
				Debug.Log("SysMsgHandler:ShowAutoCloseMsg: Display system msg panel content id: " + contentID);
			}
			ValidationUtil.NumericIsNullOrZero(time, "ShowInfoMsgWithoutBtn().time");
			QueryData queryData = new QueryData();
			queryData.SetDelay(time, cb);
			queryData.AddContentQuery(5, contentID, contentArgs);
			queryData.SetCloseCb(cb);
			queryData.SetArgs(contentArgs);
			ShowMsg(queryData);
		}

		public void ShowAutoCloseMsg(string content, float time, Action<UnitSettingOption[]> cb, UnitSettingOption[] contentArgs)
		{
			if (BR.GDeveLog)
			{
				Debug.Log("SysMsgHandler:ShowAutoCloseMsg: Display system msg panel content: " + content);
			}
			ValidationUtil.NumericIsNullOrZero(time, "ShowInfoMsgWithoutBtn().time");
			QueryData queryData = new QueryData();
			queryData.SetDelay(time, cb);
			queryData.AddContentQuery(5, content, contentArgs);
			queryData.SetCloseCb(cb);
			queryData.SetArgs(contentArgs);
			ShowMsg(queryData);
		}

		public void ShowConfirmMsg(int contentID, Action<UnitSettingOption[]> cb, params UnitSettingOption[] contentArgs)
		{
			if (BR.GDeveLog)
			{
				Debug.Log("SysMsgHandler:ShowConfirmMsg: Display system msg panel content id: " + contentID);
			}
			QueryData queryData = new QueryData();
			queryData.SetCloseCb(cb);
			queryData.AddContentQuery(5, contentID, contentArgs);
			queryData.AddButtonQuery(2, 13, cb, contentArgs);
			queryData.SetArgs(contentArgs);
			ShowMsg(queryData);
		}

		public void ShowConfirmMsg(string strMsg, Action<UnitSettingOption[]> cb, params UnitSettingOption[] contentArgs)
		{
			QueryData queryData = new QueryData();
			queryData.SetCloseCb(cb);
			queryData.AddContentQuery(5, strMsg, contentArgs);
			queryData.AddButtonQuery(2, 13, cb, contentArgs);
			queryData.SetArgs(contentArgs);
			ShowMsg(queryData);
		}

		public void ShowConfirmMsg(string strMsg, string confirmMsg, Action<UnitSettingOption[]> cb, params UnitSettingOption[] contentArgs)
		{
			QueryData queryData = new QueryData();
			queryData.SetCloseCb(cb);
			queryData.AddContentQuery(5, strMsg, contentArgs);
			queryData.AddQuery(2, 0, confirmMsg, cb, contentArgs);
			queryData.SetArgs(contentArgs);
			ShowMsg(queryData);
		}

		public void ShowConfirmMsgDailyNotify(int contentID, string key, Action<UnitSettingOption[]> cb, params UnitSettingOption[] contentArgs)
		{
			if (BR.GDeveLog)
			{
				Debug.Log("SysMsgHandler:ShowConfirmMsgDailyNotify: Display system msg panel content id: " + contentID);
			}
			QueryData queryData = new QueryData();
			queryData.SetCloseCb(cb);
			queryData.AddContentQuery(5, contentID, contentArgs);
			queryData.AddButtonQuery(2, 13, cb, contentArgs);
			queryData.SetArgs(contentArgs);
			if (key != string.Empty)
			{
				queryData.SetDailyNotify(key, cb);
			}
			ShowMsg(queryData);
		}

		public void ShowConfirmAndCancelMsg(int contentID, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			ShowConfirmAndCancelMsg(contentID, 13, 14, confirmCb, cancelCb, contentArgs);
		}

		public void ShowConfirmAndCancelMsgDailyNotify(int contentID, string key, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			ShowConfirmAndCancelMsgDailyNotify(contentID, key, 13, 14, confirmCb, cancelCb, contentArgs);
		}

		public void ShowConfirmAndCancelMsg(string content, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			ShowConfirmAndCancelMsg(content, 13, 14, confirmCb, cancelCb, contentArgs);
		}

		public void ShowConfirmAndCancelMsg(int contentID, bool isDimmerBg, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			ShowConfirmAndCancelMsg(contentID, isDimmerBg, 13, 14, confirmCb, cancelCb, contentArgs);
		}

		public void ShowConfirmAndCancelMsg(int contentID, int confirmId, int cacelId, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			if (BR.GDeveLog)
			{
				Debug.Log("SysMsgHandler:ShowConfirmAndCancelMsg: Display system msg panel content id: " + contentID);
			}
			QueryData queryData = new QueryData();
			queryData.SetCloseCb(cancelCb);
			queryData.AddButtonQuery(1, confirmId, confirmCb, contentArgs);
			queryData.AddButtonQuery(3, cacelId, cancelCb, contentArgs);
			queryData.AddContentQuery(5, contentID, contentArgs);
			queryData.SetArgs(contentArgs);
			ShowMsg(queryData);
		}

		public void ShowConfirmAndCancelMsgDailyNotify(int contentID, string key, int confirmId, int cacelId, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			if (BR.GDeveLog)
			{
				Debug.Log("SysMsgHandler:ShowConfirmAndCancelMsgDailyNotify: Display system msg panel content id: " + contentID);
			}
			QueryData queryData = new QueryData();
			queryData.SetCloseCb(cancelCb);
			queryData.AddButtonQuery(1, confirmId, confirmCb, contentArgs);
			queryData.AddButtonQuery(3, cacelId, cancelCb, contentArgs);
			queryData.AddContentQuery(5, contentID, contentArgs);
			queryData.SetArgs(contentArgs);
			if (key != string.Empty)
			{
				queryData.SetDailyNotify(key, confirmCb);
			}
			ShowMsg(queryData);
		}

		public void ShowConfirmAndCancelMsg(string strMsg, int confirmId, int cacelId, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			if (BR.GDeveLog)
			{
				Debug.Log("SysMsgHandler:ShowConfirmAndCancelMsg: Display system msg panel content:" + strMsg);
			}
			QueryData queryData = new QueryData();
			queryData.SetCloseCb(cancelCb);
			queryData.AddButtonQuery(1, confirmId, confirmCb, contentArgs);
			queryData.AddButtonQuery(3, cacelId, cancelCb, contentArgs);
			queryData.AddContentQuery(5, strMsg, contentArgs);
			queryData.SetArgs(contentArgs);
			ShowMsg(queryData);
		}

		public void ShowConfirmAndCancelMsg(string strMsg, string confirmMsg, string cancelMsg, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			if (BR.GDeveLog)
			{
				Debug.Log("SysMsgHandler:ShowConfirmAndCancelMsg: Display system msg panel content:" + strMsg);
			}
			QueryData queryData = new QueryData();
			queryData.SetCloseCb(cancelCb);
			queryData.AddButtonQuery(1, confirmMsg, confirmCb, contentArgs);
			queryData.AddButtonQuery(3, cancelMsg, cancelCb, contentArgs);
			queryData.AddContentQuery(5, strMsg, contentArgs);
			queryData.SetArgs(contentArgs);
			ShowMsg(queryData);
		}

		public void ShowConfirmAndCancelMsg(int contentID, bool isDimmerBg, int confirmId, int cacelId, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			if (BR.GDeveLog)
			{
				Debug.Log("SysMsgHandler:ShowConfirmAndCancelMsg: Display system msg panel content id: " + contentID);
			}
			QueryData queryData = new QueryData();
			queryData.SetCloseCb(cancelCb);
			queryData.AddButtonQuery(1, confirmId, confirmCb, contentArgs);
			queryData.AddButtonQuery(3, cacelId, cancelCb, contentArgs);
			queryData.AddContentQuery(5, contentID, contentArgs);
			queryData.SetArgs(contentArgs);
			ShowMsg(queryData, isDimmerBg);
		}

		public void ShowMaintainMsg(string strMsg, Action<UnitSettingOption[]> cancelCb, Action<UnitSettingOption[]> confirmCb, string url)
		{
			QueryData queryData = new QueryData();
			queryData.SetCloseCb(cancelCb);
			if (BR.GPlayerAcc.GameSdkType == GameSdkType.BiliUO || BR.GPlayerAcc.GameSdkType == GameSdkType.UO)
			{
				queryData.AddQuery(2, 0, SysMsgString.CloseGame, cancelCb, (UnitSettingOption[])null);
			}
			else
			{
				queryData.AddQuery(1, 0, SysMsgString.CloseGame, cancelCb, (UnitSettingOption[])null);
				queryData.AddQuery(3, 0, SysMsgString.ShowBulletin, confirmCb, UnitSettingOption.TextFormatParam(url));
			}
			queryData.AddContentQuery(5, strMsg, (UnitSettingOption[])null);
			queryData.SetArgs(null);
			ShowMsg(queryData);
		}

		public void ShowMsg(QueryData data)
		{
			if (Panel.IsWorking)
			{
				_msgQueue.Enqueue(data);
				return;
			}
			Panel.DimmerBgController(isDimmerBg: true);
			OpenPanel(data);
		}

		public void ShowMsg(QueryData data, bool isDimmerBg)
		{
			if (Panel.IsWorking)
			{
				_msgQueue.Enqueue(data);
				return;
			}
			OpenPanel(data);
			Panel.DimmerBgController(isDimmerBg);
		}

		public void CloseMsg()
		{
			if (Panel.IsActive)
			{
				Panel.CloseSysMsg();
			}
		}

		private void InitPanel()
		{
			_panel = BR.GCorePanelMgr.GetPanel<PanelSysMsg>("panel_sysmsg");
			if (_panel != null)
			{
				PanelSysMsg panel = _panel;
				panel.OnFinished = (Action)Delegate.Combine(panel.OnFinished, new Action(OnPanelInitFinishDo));
			}
			else
			{
				Debug.LogWarning("SysMsgHandler:ShowConfirmAndCancelMsg: Panel didn't load finish, check you have loaded \"panel_sysmsg\"");
			}
		}

		private void OnPanelInitFinishDo()
		{
			if (_msgQueue.Count > 0)
			{
				ShowMsg(_msgQueue.Dequeue());
			}
			else
			{
				BR.GCorePanelMgr.ClosePanel("panel_sysmsg");
			}
		}

		private void OpenPanel(QueryData data)
		{
			if (!Panel.IsActive)
			{
				PanelTool.OpenSystemMsgPanel();
			}
			Panel.ShowMsg(data);
		}
	}
}
