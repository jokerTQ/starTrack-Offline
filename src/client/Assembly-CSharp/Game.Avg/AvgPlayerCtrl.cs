using System;
using System.Collections.Generic;
using Game.Avg.Event;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Res;
using Game.Gui.Panel;
using Game.Player.Trigger;
using Game.Res;
using Game.Res.Audio;
using Game.Res.AvgRes;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Avg
{
	public class AvgPlayerCtrl : MonoBehaviour
	{
		private const int _AVG_PANEL_DEPTH = 900;

		private PanelAvg _panelAvg;

		private PanelAvgWindow _panelWindow;

		private GameObject _temp_1;

		private GameObject _temp_2;

		private int _triggerID;

		private AvgPlayCmd _playCmd;

		public Action CbInitDone;

		public Action CBAvgFinish;

		public bool IsGMCommand;

		private bool _isPlaying;

		private List<AvgPlayCmd> _playQueue;

		private AudioChannel.AudioChannelCmd _resumeChannelCmd;

		private BgmStatusType _bgmStatus;

		private ResAgent _resAgent;

		private bool _play;

		private AvgPlayCmd _mcPlayCmd;

		public bool IsPanelOpen { get; private set; }

		public bool IsPlaying
		{
			get
			{
				return _isPlaying;
			}
			private set
			{
			}
		}

		private void Awake()
		{
			Init();
		}

		private void Update()
		{
			if (_play && _playQueue != null)
			{
				if (_playQueue.Count > 0 && !_isPlaying)
				{
					Play(_playQueue[0]);
				}
				else
				{
					_play = false;
				}
			}
		}

		public bool HasPlayCmdInQueue()
		{
			if (_playQueue.Count > 0)
			{
				return true;
			}
			return false;
		}

		public void AddPlayCmd(AvgPlayCmd cmd)
		{
			_playQueue.Add(cmd);
		}

		public void Play()
		{
			_play = true;
		}

		public void Play(AvgPlayCmd cmd)
		{
			if (_isPlaying)
			{
				_playQueue.Add(cmd);
				_play = true;
			}
			else if (cmd.PlayData == null)
			{
				SetandPlayData(cmd);
				_isPlaying = true;
			}
			else
			{
				InitPlayer(cmd);
				_isPlaying = true;
			}
		}

		public void Close()
		{
			BR.GPanelMgr.DelPanelAliveRef(this);
			if (_panelAvg != null)
			{
				BR.GCorePanelMgr.ClosePanel("panel_avg_1");
			}
			if (_panelWindow != null)
			{
				BR.GCorePanelMgr.ClosePanel("panel_avg_2");
			}
			_triggerID = 0;
			IsPanelOpen = false;
			_isPlaying = false;
		}

		private void Init()
		{
			_resAgent = base.gameObject.AddComponent<ResAgent>();
			_playQueue = new List<AvgPlayCmd>();
		}

		private void InitPlayer(AvgPlayCmd cmd)
		{
			_playCmd = cmd;
			BR.GPanelMgr.AddPanelAliveRef("panel_avg_1", this);
			switch (cmd.PlayData.Template)
			{
			case AvgTemplate.Template1:
				if (BR.GCorePanelMgr.HasPanel("panel_avg_2"))
				{
					BR.GCorePanelMgr.ClosePanel("panel_avg_2");
				}
				if (_playCmd.Anchor == PanelAnchor.Center)
				{
					_playCmd.Anchor = PanelAnchor.Center;
				}
				BR.GCorePanelMgr.LaunchPanel("panel_avg_1", _playCmd.Anchor, CbPanelLoaded, PanelControlOption.ActivePanel, 900, PanelGroup.GameTopUI);
				IsPanelOpen = true;
				break;
			case AvgTemplate.Template2:
				if (BR.GCorePanelMgr.HasPanel("panel_avg_1"))
				{
					BR.GCorePanelMgr.ClosePanel("panel_avg_1");
				}
				if (_playCmd.Anchor == PanelAnchor.Center)
				{
					_playCmd.Anchor = PanelAnchor.Bottom_Right;
				}
				BR.GCorePanelMgr.LaunchPanel("panel_avg_2", _playCmd.Anchor, CbPanelLoaded, PanelControlOption.ActivePanel, 900, PanelGroup.GameTopUI);
				IsPanelOpen = true;
				break;
			}
		}

		private void OnAvgPlayComplete(AvgEvent evt)
		{
			_bgmStatus = ((!IsGMCommand) ? evt.IsBgmCrossScene : BgmStatusType.Resume);
			if (_panelAvg != null)
			{
				_panelAvg.Event.RemoveExistListener(2, OnAvgPlayComplete);
				_panelAvg.Event.RemoveExistListener(3, OnAvgOptionClick);
			}
			if (_panelWindow != null)
			{
				_panelWindow.Event.RemoveExistListener(2, OnAvgPlayComplete);
				_panelWindow.Event.RemoveExistListener(3, OnAvgOptionClick);
			}
			if (IsGMCommand)
			{
				Close();
				OnAvgFinish();
				return;
			}
			if (evt.EventID != 0)
			{
				try
				{
					if (_triggerID != 0 && _triggerID == evt.EventID)
					{
						Log.Warn("Duplicate invoke avg complete event do not trigger trigger id:{0}", _triggerID);
					}
					else
					{
						_triggerID = evt.EventID;
						AvgTrigger(evt.EventID);
					}
					return;
				}
				catch
				{
					Close();
					_playQueue.Remove(_playCmd);
					Log.Warn("can not trigger id {0}", evt.EventID);
					return;
				}
			}
			OnAvgFinish();
		}

		private void OnAvgFinish()
		{
			_playQueue.Remove(_playCmd);
			_isPlaying = false;
			switch (_bgmStatus)
			{
			case BgmStatusType.Resume:
				if (_resumeChannelCmd != null)
				{
					BR.GAudioMgr.GetChannel(Game.Res.Audio.AudioType.Bgm, 0).Play(_resumeChannelCmd);
				}
				break;
			case BgmStatusType.CrossScene:
				BR.GAudioMgr.Ignore(Game.Res.Audio.AudioType.Bgm, 1);
				break;
			}
			if (CBAvgFinish != null)
			{
				CBAvgFinish();
			}
		}

		private void OnAvgOptionClick(AvgEvent evt)
		{
			if (evt.EventID != 0)
			{
				try
				{
					AvgTrigger(evt.EventID);
				}
				catch
				{
					Close();
					Log.Error("can not trigger id {0}", evt.EventID);
				}
			}
		}

		private void AvgTrigger(int triggerId)
		{
			BR.GPanelMgr.RegPureNeedShow("AvgTrigger");
			Timing.RunCoroutine(DelaySendTrigger(triggerId));
		}

		private IEnumerator<float> DelaySendTrigger(int triggerId)
		{
			yield return Timing.WaitForSeconds(0.3f);
			SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(triggerId);
			SingletonBase<PlayerTrigger>.Instance.Event.AddNotExistListener(1, CBTriggerEvent);
			SingletonBase<PlayerTrigger>.Instance.Event.AddNotExistListener(2, CBTriggerEventFailed);
		}

		private void CbPanelLoaded(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			AvgPanelBase avgPanelBase = resObj.basePanel as AvgPanelBase;
			AvgTemplate templateType = avgPanelBase.TemplateType;
			if (resException == null)
			{
				switch (templateType)
				{
				case AvgTemplate.Template1:
					_panelAvg = BR.GCorePanelMgr.GetPanel<PanelAvg>("panel_avg_1");
					_panelAvg.Event.AddNotExistListener(2, OnAvgPlayComplete);
					_panelAvg.Event.AddNotExistListener(3, OnAvgOptionClick);
					_panelAvg.SetAndPlay(_playCmd.PlayData);
					break;
				case AvgTemplate.Template2:
					_panelWindow = BR.GCorePanelMgr.GetPanel<PanelAvgWindow>("panel_avg_2");
					_panelWindow.Event.AddNotExistListener(2, OnAvgPlayComplete);
					_panelWindow.Event.AddNotExistListener(3, OnAvgOptionClick);
					_panelWindow.SetAndPlay(_playCmd.PlayData);
					break;
				}
			}
		}

		private void SetandPlayData(AvgPlayCmd cmd)
		{
			string folder = $"data/avg/data/{cmd.AvgID.ToString()}";
			string text = cmd.AvgID.ToString();
			ResAgentCmd<ScriptableObject> resAgentCmd = new ResAgentCmd<ScriptableObject>();
			AvgResSpec avgResSpec = new AvgResSpec();
			avgResSpec.SetDataToLoad(folder, text);
			resAgentCmd.Spec = avgResSpec;
			_resAgent.AddCommand(Game.Res.ResType.AvgData, text, resAgentCmd);
			_mcPlayCmd = cmd;
			_resAgent.CallBack = OnGetAvgDataCallBack;
			_resAgent.ResetProgress();
			_resAgent.ExecuteAllCmd(0f);
		}

		private void OnGetAvgDataCallBack()
		{
			ScriptableObject @object = _resAgent.GetObject<ScriptableObject>(Game.Res.ResType.AvgData, _mcPlayCmd.AvgID.ToString());
			if (@object == null)
			{
				BR.GSceneMgr.ShowConfirmMsg(5, null);
			}
			AvgPlayData avgPlayData = @object as AvgPlayData;
			_mcPlayCmd.PlayData = avgPlayData;
			_bgmStatus = ((!IsGMCommand) ? avgPlayData.bgmStatus.type : BgmStatusType.Resume);
			AudioChannel.AudioChannelCmd playingCmd = BR.GAudioMgr.GetChannel(Game.Res.Audio.AudioType.Bgm, 0).PlayingCmd;
			if (playingCmd != null)
			{
				_resumeChannelCmd = playingCmd;
			}
			InitPlayer(_mcPlayCmd);
			_mcPlayCmd = null;
		}

		private void CBTriggerEventFailed(TriggerEvent evt)
		{
			BR.GPanelMgr.UnRegPureNeedShow("AvgTrigger");
			TriggerFailedEventArgs triggerFailedEventArgs = (TriggerFailedEventArgs)evt.EventArgs;
			OnTriggerEvent(triggerFailedEventArgs.Id);
		}

		private void CBTriggerEvent(TriggerEvent evt)
		{
			BR.GPanelMgr.UnRegPureNeedShow("AvgTrigger");
			TriggerTriggeredEventArgs triggerTriggeredEventArgs = (TriggerTriggeredEventArgs)evt.EventArgs;
			OnTriggerEvent(triggerTriggeredEventArgs.Id);
		}

		private void OnTriggerEvent(int id)
		{
			if (BR.GDeveLog)
			{
				Log.Info("avg recive trigger event trigger id = {0}", id);
			}
			if (_triggerID == id)
			{
				OnAvgFinish();
				SingletonBase<PlayerTrigger>.Instance.Event.RemoveExistListener(1, CBTriggerEvent);
				SingletonBase<PlayerTrigger>.Instance.Event.RemoveExistListener(2, CBTriggerEventFailed);
			}
		}
	}
}
