using System;
using System.Collections.Generic;
using Game.Common;
using Game.Console;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Core.Player;
using Game.Core.Util;
using Game.Design;
using Game.Gui.Panel;
using Game.Res.Atlas;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;

namespace Game.Player.General
{
	public sealed class PlayerGeneral : PlayerBase<PlayerGeneral>
	{
		[JsonObject(MemberSerialization.OptIn)]
		private sealed class GeneralSyncData
		{
			[JsonProperty("acc")]
			public string acc;

			[JsonProperty("uid")]
			public string uid;

			[JsonProperty("ptype")]
			public int ptype;

			[JsonProperty("pid")]
			public string pid;

			[JsonProperty("authority")]
			public GeneralAuthority authority;

			[JsonProperty("checkpoint_id")]
			public CheckpointId checkpointId;

			[JsonProperty("name")]
			public string name;

			[JsonProperty("teamname")]
			public string teamname;

			[JsonProperty("context")]
			public string context;

			[JsonProperty("tutorial")]
			public string tutorial;

			[JsonProperty("login")]
			public int login;

			[JsonProperty("first_login")]
			public int firstLogin;

			[JsonProperty("last_login")]
			public int lastLogin;

			[JsonProperty("last_lv_up_time")]
			public int lastLvUpTime;

			[JsonProperty("change_name_cnt")]
			public int changeNameCnt;

			[JsonProperty("design_timestamps")]
			public Dictionary<string, int> designTimeStamps;

			[JsonProperty("is_first_login")]
			public bool isFirstLogin;

			[JsonProperty("age")]
			public int age;

			[JsonProperty("sex")]
			public int sex;

			[JsonProperty("area")]
			public int area;

			[JsonProperty("icon")]
			public int icon;

			[JsonProperty("servers")]
			public Dictionary<string, LoginServer> servers;
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class GeneralAuthority
		{
			[JsonProperty("acc_enabled")]
			public bool accEnabled;

			[JsonProperty("gm_enabled")]
			public bool gmEnabled;

			[JsonProperty("console_enabled")]
			public bool consoleEnabled;
		}

		public delegate void changeName_Reply(List<uint> intargs, List<string> strargs);

		public static changeName_Reply CB_ChangeName;

		public bool alreadyShowPandora;

		public EventDispatcher<GeneralEvent> Event { get; private set; }

		public string Acc { get; private set; }

		public string Uid { get; private set; }

		public int Ptype { get; private set; }

		public string Pid { get; private set; }

		public bool AccEnabled { get; private set; }

		public bool GmEnabled { get; private set; }

		public bool ConsoleEnabled { get; private set; }

		public CheckpointId CheckpointId { get; private set; }

		public string Name { get; private set; }

		public string TeamName { get; private set; }

		public string Context { get; private set; }

		public int LoginTime { get; private set; }

		public int FirstLoginTime { get; private set; }

		public int LastLoginTime { get; private set; }

		public int LastLvUpTime { get; private set; }

		public int ChangeNameCnt { get; private set; }

		public Dictionary<string, uint> Tutorial { get; private set; }

		public Dictionary<string, int> DesignTimeStamps { get; private set; }

		public bool IsTutorial { get; private set; }

		public bool IsFirstLogin { get; private set; }

		public int Age { get; private set; }

		public int Sex { get; private set; }

		public int Area { get; private set; }

		public int Icon { get; private set; }

		public Dictionary<string, LoginServer> Servers { get; private set; }

		public void OnClientCmdReceived(GeneralRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case GeneralRpcClientCmd.Sync:
				HandleSyncCmd(intargs, strargs);
				break;
			case GeneralRpcClientCmd.Tutorial_UI:
				if (intargs.Count == 1)
				{
					ShowTutorialUI((int)intargs[0]);
				}
				break;
			case GeneralRpcClientCmd.SetName_Reply:
				ChangeName_Reply(intargs, strargs);
				break;
			case GeneralRpcClientCmd.ShowMsg:
				if (strargs.Count > 0)
				{
					BR.GSceneMgr.ShowConfirmMsg((int)intargs[0], null, UnitSettingOption.TextFormatParam(strargs.ToArray()));
				}
				else
				{
					BR.GSceneMgr.ShowConfirmMsg((int)intargs[0], (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				if (intargs.Count > 1 && intargs[1] == 1)
				{
					BR.GPanelMgr.RemoveAllLoadingList();
				}
				break;
			case GeneralRpcClientCmd.CheckCustomerService:
				CheckCustomerServiceReply(intargs, strargs);
				break;
			case GeneralRpcClientCmd.Error:
				HandleErrorCmd(intargs, strargs);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		public void SendSyncCmd()
		{
			ServerRpc.PlayerGeneralServerCmd(256u, null, null);
		}

		public void SendUpdateTutorialDataCmd(uint tutID)
		{
			List<uint> list = new List<uint>();
			list.Add(tutID);
			ServerRpc.PlayerGeneralServerCmd(272u, list, null);
		}

		public void AskCustomerService()
		{
			ServerRpc.PlayerGeneralServerCmd(277u, null, null);
		}

		public void RequestServerChangeName(string name)
		{
			List<string> list = new List<string>();
			list.Add(name);
			ServerRpc.PlayerGeneralServerCmd(275u, null, list);
		}

		public void RequestServerSetContext(string context)
		{
			List<string> list = new List<string>();
			list.Add(context);
			ServerRpc.PlayerGeneralServerCmd(274u, null, list);
		}

		public void RequestServerSetPersonal(uint age, uint sex, uint icon, uint area, string team_name)
		{
			List<uint> list = new List<uint>();
			List<string> list2 = new List<string>();
			list.Add(age);
			list.Add(sex);
			list.Add(icon);
			list.Add(area);
			list2.Add(team_name);
			ServerRpc.PlayerGeneralServerCmd(276u, list, list2);
		}

		public AsyncOpBase SendSyncCmd(float timeout)
		{
			SendSyncCmd();
			return WaitRpcEvents(timeout, 1);
		}

		private void HandleSyncCmd(List<uint> intargs, List<string> strargs)
		{
			string json = strargs[0];
			GeneralSyncData obj = null;
			if (JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				Acc = obj.acc;
				Uid = obj.uid;
				AccEnabled = obj.authority != null && obj.authority.accEnabled;
				GmEnabled = obj.authority != null && obj.authority.gmEnabled;
				ConsoleEnabled = obj.authority != null && obj.authority.consoleEnabled;
				CheckpointId = obj.checkpointId;
				Name = obj.name;
				TeamName = obj.teamname;
				Context = obj.context;
				LoginTime = obj.login;
				FirstLoginTime = obj.firstLogin;
				LastLoginTime = obj.lastLogin;
				LastLvUpTime = obj.lastLvUpTime;
				ChangeNameCnt = obj.changeNameCnt;
				DesignTimeStamps = ((obj.designTimeStamps == null) ? new Dictionary<string, int>() : obj.designTimeStamps);
				Ptype = obj.ptype;
				Pid = obj.pid;
				IsFirstLogin = obj.isFirstLogin;
				Age = obj.age;
				Sex = obj.sex;
				Area = obj.area;
				Icon = obj.icon;
				Servers = obj.servers;
				SingletonBase<ConsoleManager>.Instance.CheckBtnShowup();
				try
				{
					Tutorial = JsonConvert.DeserializeObject<Dictionary<string, uint>>(obj.tutorial);
				}
				catch (JsonSerializationException ex)
				{
					Log.Error("Tutorial deserialize error: {0} raw json: '{1}'", ex.Message, obj.tutorial);
					return;
				}
				Event.Dispatch(1, new GeneralEvent());
			}
		}

		private void HandleErrorCmd(List<uint> intargs, List<string> strargs)
		{
			GeneralRpcErrno errno = (GeneralRpcErrno)intargs[0];
			GeneralRpcErrorEventArgs generalRpcErrorEventArgs = new GeneralRpcErrorEventArgs();
			generalRpcErrorEventArgs.Errno = errno;
			GeneralRpcErrorEventArgs eventArgs = generalRpcErrorEventArgs;
			Event.Dispatch(2, new GeneralEvent(eventArgs));
		}

		public void ChangeName_Reply(List<uint> intargs, List<string> strargs)
		{
			if (CB_ChangeName != null)
			{
				CB_ChangeName(intargs, strargs);
			}
		}

		private void CheckCustomerServiceReply(List<uint> intargs, List<string> strargs)
		{
			bool isEnable = intargs[0] == 1;
			PanelOption panel = BR.GCorePanelMgr.GetPanel<PanelOption>();
			panel.ReplyCustomerService(isEnable);
		}

		private EventWaiter<GeneralEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<GeneralEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<GeneralEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerGeneral>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(2);
			eventWaiter.OnInterrupted = delegate(GeneralEvent evt)
			{
				GeneralRpcErrorEventArgs generalRpcErrorEventArgs = (GeneralRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(generalRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private GeneralException RpcErrorToException(GeneralRpcErrno errno)
		{
			if (errno == GeneralRpcErrno.CooldownNotOver)
			{
				return new GeneralException(16);
			}
			return new GeneralException(17, errno);
		}

		private void CbPanel_OnOpen(PanelEvent evt)
		{
			if (!(evt.PanelName == "panel_utility_tutorial"))
			{
				OnTutorialByPanelName(evt.PanelName);
			}
		}

		public void OnTutorialByPanelName(string panelName)
		{
			if (BR.GRTDesignMgr.IsLoading || RTDesignUtil.TutorialForm == null)
			{
				return;
			}
			R_DesignTutorialRow tutorialID_PanelName = RTDesignUtil.TutorialForm.GetTutorialID_PanelName(panelName);
			if (tutorialID_PanelName.IsAvailable() && !Tutorial.ContainsKey(tutorialID_PanelName.Id.ToString()))
			{
				PanelUtilityTutorial panel = BR.GCorePanelMgr.GetPanel<PanelUtilityTutorial>();
				if ((bool)panel)
				{
					panel._BookTutorial.PushToTutorialQueue(tutorialID_PanelName.Id);
					SendUpdateTutorialDataCmd((uint)tutorialID_PanelName.Id);
				}
			}
		}

		public void ShowTutorialUI(int tutorialID)
		{
			PanelUtilityTutorial panel = BR.GCorePanelMgr.GetPanel<PanelUtilityTutorial>();
			if ((bool)panel && (bool)panel._BookTutorial)
			{
				panel._BookTutorial.PushToTutorialQueue(tutorialID);
			}
		}

		public void ShowIconSprite(int iconDesignID, UISprite sprite)
		{
			if (iconDesignID == 0)
			{
				iconDesignID = 1;
			}
			AtlasUtil.LoadAtlas(RTDesignUtil.RoleModelInfoForm.GetRow(iconDesignID).Portrait110, sprite);
		}

		public bool IsFirstLoginToday()
		{
			if (LastLoginTime == 0)
			{
				return true;
			}
			DateTime t = EpochTime.ToDateTime(LastLoginTime);
			DateTime t2 = t.Date.AddHours(-2.0);
			if (DateTime.Compare(t, t2) > 0)
			{
				t2 = t2.AddDays(1.0);
			}
			DateTime t3 = EpochTime.ToDateTime(EpochTime.Current);
			return DateTime.Compare(t3, t2) > 0;
		}

		private void Awake()
		{
			Event = new EventDispatcher<GeneralEvent>();
			Acc = string.Empty;
			Uid = string.Empty;
			Ptype = 0;
			Pid = string.Empty;
			AccEnabled = false;
			GmEnabled = false;
			ConsoleEnabled = false;
			CheckpointId = CheckpointId.Init;
			Name = string.Empty;
			TeamName = string.Empty;
			Context = string.Empty;
			ChangeNameCnt = 0;
			Tutorial = new Dictionary<string, uint>();
			IsTutorial = false;
			LastLoginTime = 0;
			PanelManager.AddNotExistListener(3, CbPanel_OnOpen);
			PanelUtilityTutorial.Event.AddNotExistListener(1, StartTutorial);
			PanelUtilityTutorial.Event.AddNotExistListener(2, FinishTutorial);
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				PanelManager.RemoveExistListener(3, CbPanel_OnOpen);
				PanelUtilityTutorial.Event.RemoveExistListener(1, StartTutorial);
				PanelUtilityTutorial.Event.RemoveExistListener(2, FinishTutorial);
			}
		}

		private void StartTutorial(PanelUtilityTutorialEvent evt)
		{
			IsTutorial = true;
		}

		private void FinishTutorial(PanelUtilityTutorialEvent evt)
		{
			IsTutorial = false;
		}
	}
}
