using System;
using System.Collections.Generic;
using Defines;
using Game.Common;
using Game.Core.Common;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelSysMsgUtil : SingletonBase<PanelSysMsgUtil>
	{
		private PanelSysMsg _panelSysMsg;

		private Queue<QueryData> _msgQueue;

		public bool ConfirmDownloadFlag;

		public bool ConfirmOpenBulltinFlag;

		public bool IsPanelReady { get; private set; }

		public void OnCreate(PanelSysMsg _pnl)
		{
			_panelSysMsg = _pnl;
			IsPanelReady = _panelSysMsg;
			InitPanelSysMsg();
		}

		public void ShowConfirmMsgAndReturnInit(string strMsg)
		{
			Action<UnitSettingOption[]> cb = CommonUtil.RestartGame;
			ShowConfirmMsg(strMsg, cb, (UnitSettingOption[])null);
		}

		public void ShowConfirmMsgCloseGame(string strMsg)
		{
			Action<UnitSettingOption[]> cb = CloseGame;
			ShowConfirmMsg(strMsg, cb);
		}

		public void ShowConfirmMsg(string strMsg, Action<UnitSettingOption[]> cb)
		{
			ShowConfirmMsg(strMsg, cb, (UnitSettingOption[])null);
		}

		public void ShowConfirmMsg(string strMsg, Action<UnitSettingOption[]> cb, params UnitSettingOption[] contentArgs)
		{
			QueryData queryData = new QueryData();
			queryData.SetCloseCb(cb);
			queryData.AddContentQuery(5, strMsg, contentArgs);
			queryData.AddQuery(2, 0, SysMsgString.Confirm, cb, contentArgs);
			queryData.SetArgs(contentArgs);
			ShowMsg(queryData);
		}

		public void ShowConfirmAndCancelMsg(string strMsg, Action<UnitSettingOption[]> confirmCb, Action<UnitSettingOption[]> cancelCb, params UnitSettingOption[] contentArgs)
		{
			QueryData queryData = new QueryData();
			queryData.SetCloseCb(cancelCb);
			queryData.AddQuery(1, 0, SysMsgString.Confirm, confirmCb, contentArgs);
			queryData.AddQuery(3, 0, SysMsgString.Cancel, cancelCb, contentArgs);
			queryData.AddContentQuery(5, strMsg, contentArgs);
			queryData.SetArgs(contentArgs);
			ShowMsg(queryData);
		}

		public void ShowDownloadNeedWifiMsg(string strMsg)
		{
			ConfirmDownloadFlag = false;
			Action<UnitSettingOption[]> cb = ConfirmDownload;
			Action<UnitSettingOption[]> action = CloseGame;
			QueryData queryData = new QueryData();
			queryData.SetCloseCb(action);
			queryData.AddQuery(1, 0, SysMsgString.ConfirmDownload, cb, (UnitSettingOption[])null);
			queryData.AddQuery(3, 0, SysMsgString.CloseGame, action, (UnitSettingOption[])null);
			queryData.AddContentQuery(5, strMsg, (UnitSettingOption[])null);
			queryData.SetArgs(null);
			ShowMsg(queryData);
		}

		public void ShowMaintainMsg(string strMsg, string url)
		{
			ConfirmOpenBulltinFlag = false;
			Action<UnitSettingOption[]> cb = OpenBulltinUrl;
			Action<UnitSettingOption[]> action = CloseGame;
			QueryData queryData = new QueryData();
			queryData.SetCloseCb(action);
			if (BR.GPlayerAcc.GameSdkType == GameSdkType.BiliUO || BR.GPlayerAcc.GameSdkType == GameSdkType.UO)
			{
				queryData.AddQuery(2, 0, SysMsgString.CloseGame, action, (UnitSettingOption[])null);
			}
			else
			{
				queryData.AddQuery(1, 0, SysMsgString.CloseGame, action, (UnitSettingOption[])null);
				queryData.AddQuery(3, 0, SysMsgString.ShowBulletin, cb, UnitSettingOption.TextFormatParam(url));
			}
			queryData.AddContentQuery(5, strMsg, (UnitSettingOption[])null);
			queryData.SetArgs(null);
			ShowMsg(queryData);
		}

		private void InitPanelSysMsg()
		{
			if (BR.GDeveLog)
			{
				Debug.Log("init panel sysmsg util");
			}
			_msgQueue = new Queue<QueryData>();
			if (_panelSysMsg != null)
			{
				PanelSysMsg panelSysMsg = _panelSysMsg;
				panelSysMsg.OnFinished = (Action)Delegate.Combine(panelSysMsg.OnFinished, (Action)delegate
				{
					if (_msgQueue.Count > 0)
					{
						ShowMsg(_msgQueue.Dequeue());
					}
					else
					{
						_panelSysMsg.SetActive(active: false);
					}
				});
			}
			else
			{
				Log.Error("SceneInit:PanelSysMsgUtil: Panel didn't load finish, check you have loaded \"panel_sysmsg\"");
			}
		}

		private void ShowMsg(QueryData data)
		{
			if (_panelSysMsg.IsWorking)
			{
				_msgQueue.Enqueue(data);
				return;
			}
			_panelSysMsg.DimmerBgController(isDimmerBg: true);
			OpenPanel(data);
		}

		private void OpenPanel(QueryData data)
		{
			if (!_panelSysMsg.IsActive)
			{
				_panelSysMsg.SetActive(active: true);
			}
			_panelSysMsg.ShowMsg(data);
		}

		private void ConfirmDownload(params UnitSettingOption[] options)
		{
			ConfirmDownloadFlag = true;
		}

		private void CloseGame(params UnitSettingOption[] options)
		{
			Application.Quit();
		}

		private void OpenBulltinUrl(UnitSettingOption[] unitSettingOption)
		{
			string[] array = unitSettingOption[0].value as string[];
			string url = array[0];
			Application.OpenURL(url);
			ConfirmOpenBulltinFlag = true;
		}

		public static Exception CheckAndShowInternetOnce()
		{
			if (BR.GDeveLog)
			{
				Debug.Log("Network NOT reachable = " + BR.GIsInternetNotReachable);
			}
			if (BR.GIsInternetNotReachable)
			{
				if ((bool)SingletonBase<PanelSysMsgUtil>.FInstanced)
				{
					SingletonBase<PanelSysMsgUtil>.FInstanced.ShowConfirmMsgAndReturnInit(SysMsgString.NetworkNotReachable);
				}
				Exception ex = new Exception(SysMsgString.NetworkNotReachable);
				Debug.LogError(ex.Message);
				return ex;
			}
			return null;
		}
	}
}
