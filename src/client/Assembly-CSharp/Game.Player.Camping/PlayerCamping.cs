using System;
using System.Collections.Generic;
using Game.Avg;
using Game.Common;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Core.Player;
using Game.Design;
using Game.Gui.Panel;
using Game.Item;
using Game.Player.Backpack;
using Game.Player.Exploration;
using Game.Player.Role;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Camping
{
	public sealed class PlayerCamping : PlayerBase<PlayerCamping>
	{
		private PanelCampMonitor panelCampMonitor;

		public AvgPlayerCtrl AvgCtrl;

		public Dictionary<string, uint> CampingUsedData;

		public bool isCamping;

		public EventDispatcher<CampingEvent> Event { get; private set; }

		private void Awake()
		{
			Event = new EventDispatcher<CampingEvent>();
			CampingUsedData = new Dictionary<string, uint>();
		}

		public void OnClientCmdReceived(CampingRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case CampingRpcClientCmd.sync:
				CampingSyncReply(intargs, strargs);
				break;
			case CampingRpcClientCmd.use_camping_reply:
				UseCampingItemReply(intargs, strargs);
				break;
			case CampingRpcClientCmd.exit_camping_reply:
				ExitCampingReply(intargs, strargs);
				break;
			case CampingRpcClientCmd.camping_talk_reply:
				CampingTalkReply(intargs);
				break;
			case CampingRpcClientCmd.camping_gift_reply:
				CampingGiftReply(intargs, strargs);
				break;
			case CampingRpcClientCmd.camping_used:
				CampingUsedReply();
				break;
			case CampingRpcClientCmd.ap_empty:
				CampingAPEmptyReply();
				break;
			case CampingRpcClientCmd.trade_reply:
				CampingTradeReply(intargs);
				break;
			case CampingRpcClientCmd.capua_reply:
				CampingCAPUAReply();
				break;
			case CampingRpcClientCmd.dungeon_campinged:
				CampingCampingedReply();
				break;
			case CampingRpcClientCmd.error:
				CampingErrorReply(intargs);
				break;
			}
		}

		private void CampingSyncReply(List<uint> intargs, List<string> strargs)
		{
			if (strargs.Count == 1)
			{
				if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref CampingUsedData))
				{
					Log.Error("CampingSyncReply deserialize error");
				}
				Log.Info("AP=>" + CampingUsedData["AP"] + "usedCnt=>" + CampingUsedData.Count);
				Event.Dispatch(1, new CampingEvent());
			}
		}

		private void UseCampingItemReply(List<uint> intargs, List<string> strargs)
		{
			int lastCityID = SingletonBase<PlayerExploration>.Instance.LastCityID;
			R_DesignExplorationCityRow r_DesignExplorationCityRow = RTDesignUtil.ExplorationCityForm.CityLookup[lastCityID];
			if (r_DesignExplorationCityRow.IsAvailable())
			{
				isCamping = true;
				CampingEvent campingEvent = new CampingEvent();
				campingEvent.EventArgs = r_DesignExplorationCityRow.CampingScene;
				Event.Dispatch(3, campingEvent);
			}
		}

		private void ExitCampingReply(List<uint> intargs, List<string> strargs)
		{
			Log.Info("===== ExitCampingReply =====");
			isCamping = false;
			Event.Dispatch(7, new CampingEvent());
		}

		private void CampingTalkReply(List<uint> intargs)
		{
			if (intargs.Count == 2)
			{
				uint avgID = intargs[0];
				uint addFriendship = intargs[1];
				Event.Dispatch(9, new CampingEvent(new CampingTalkingEventArgs
				{
					AvgID = (int)avgID,
					AddFriendship = (int)addFriendship
				}));
			}
		}

		private void CampingGiftReply(List<uint> intargs, List<string> strargs)
		{
			if (intargs.Count == 3 && strargs.Count == 1)
			{
				uint avgID = intargs[0];
				uint oriRelationValue = intargs[1];
				uint addFriendship = intargs[2];
				string roleUID = strargs[0];
				Event.Dispatch(8, new CampingEvent(new CampingGiftSentEventArgs
				{
					AvgID = (int)avgID,
					OriRelationValue = (int)oriRelationValue,
					AddFriendship = (int)addFriendship,
					RoleUID = roleUID
				}));
			}
		}

		public void CampingUsedReply()
		{
			AvgPlay(29134);
			UpdateCampMonitor(4, 0);
		}

		private void CampingAPEmptyReply()
		{
			Event.Dispatch(27, new CampingEvent());
		}

		private void CampingTradeReply(List<uint> intargs)
		{
			if (intargs.Count == 1)
			{
				uint id = intargs[0];
				OpenShop((int)id);
				UpdateCampMonitor(5);
			}
		}

		private void CampingCAPUAReply()
		{
			PanelUtil.LaunchPanel("panel_inventory", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
			UpdateCampMonitor(5);
		}

		private void CampingCampingedReply()
		{
			AvgPlay(29135);
		}

		private void CampingErrorReply(List<uint> intargs)
		{
			if (intargs.Count == 1)
			{
				int contentID = Convert.ToInt32(intargs[0]);
				BR.GSceneMgr.ShowConfirmMsg(contentID, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			Event.Dispatch(2, new CampingEvent());
		}

		public void RequestServerSync()
		{
			ServerRpc.PlayerCampingServerCmd(272u, null, null);
		}

		public void RequestServerTownCamping()
		{
			ServerRpc.PlayerCampingServerCmd(528u, null, null);
		}

		public void RequestServerExitCamping()
		{
			ServerRpc.PlayerCampingServerCmd(529u, null, null);
		}

		public void RequestServerCampingTalk(string role_uid)
		{
			List<string> list = new List<string>();
			list.Add(role_uid);
			ServerRpc.PlayerCampingServerCmd(530u, null, list);
		}

		public void RequestServerCampingGift(string role_uid, int item_id)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)item_id);
			List<string> list2 = new List<string>();
			list2.Add(role_uid);
			ServerRpc.PlayerCampingServerCmd(531u, list, list2);
		}

		public void RequestServerCampingTrade(UnitSettingOption[] unitSettingOption = null)
		{
			ServerRpc.PlayerCampingServerCmd(532u, null, null);
		}

		public void RequestServerCampingCAPUA(UnitSettingOption[] unitSettingOption = null)
		{
			ServerRpc.PlayerCampingServerCmd(533u, null, null);
		}

		public void CampingPartnerTalkBegin(RoleData role)
		{
			if (role != null)
			{
				RequestServerCampingTalk(role.uid);
			}
		}

		public void CampingPartnerTalkEnd(RoleData role)
		{
			UpdateCampMonitor(3);
			Event.Dispatch(6, new CampingEvent());
		}

		public void CampingObjectTrigger(int type)
		{
			Event.Dispatch(5, new CampingEvent());
			switch (type)
			{
			case 1:
				BR.GSceneMgr.ShowConfirmCacelMsg(7910, (Action<UnitSettingOption[]>)CB_UseTentConfirm, (Action<UnitSettingOption[]>)UseTentCancel, (UnitSettingOption[])null);
				break;
			case 6:
				UseCAPUAConfirm();
				break;
			case 5:
				UseTradeConfirm();
				break;
			}
		}

		public List<ItemStruct> GetStorageCampingGiftList()
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			List<ItemStruct> storageList = SingletonBase<PlayerBackpack>.Instance.GetStorageList(StorageGroup.CampingGift);
			for (int i = 0; i < storageList.Count; i++)
			{
				ItemStruct itemStruct = storageList[i];
				if (dictionary.ContainsKey(itemStruct.Id))
				{
					Dictionary<int, int> dictionary2;
					Dictionary<int, int> dictionary3 = (dictionary2 = dictionary);
					int id;
					int key = (id = itemStruct.Id);
					id = dictionary2[id];
					dictionary3[key] = id + itemStruct.Amount;
				}
				else
				{
					dictionary[itemStruct.Id] = itemStruct.Amount;
				}
			}
			List<ItemStruct> list = new List<ItemStruct>();
			foreach (int key2 in dictionary.Keys)
			{
				ItemStruct itemStruct2 = new ItemStruct();
				itemStruct2.Id = key2;
				itemStruct2.Amount = dictionary[key2];
				list.Add(itemStruct2);
			}
			return list;
		}

		private void AvgPlay(int id)
		{
			if (AvgCtrl == null)
			{
				AvgCtrl = new GameObject("AvgPlayerCtrl").AddComponent<AvgPlayerCtrl>();
				AvgCtrl.CBAvgFinish = CB_playComplete;
			}
			if (id > 0)
			{
				AvgCtrl.Play(new AvgPlayCmd(id));
			}
		}

		private void CB_playComplete()
		{
			AvgCtrl.Close();
			if (isCamping)
			{
				UpdateCampMonitor(2);
			}
		}

		private void CB_UseTentConfirm(UnitSettingOption[] unitSettingOption = null)
		{
			RequestServerExitCamping();
		}

		public void UseTentCancel(UnitSettingOption[] unitSettingOption = null)
		{
			Event.Dispatch(6, new CampingEvent());
		}

		public void UseCAPUAConfirm()
		{
			if (!CampingUsedData.ContainsKey("capua"))
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(7912, (Action<UnitSettingOption[]>)RequestServerCampingCAPUA, (Action<UnitSettingOption[]>)UseTentCancel, (UnitSettingOption[])null);
			}
			else
			{
				RequestServerCampingCAPUA();
			}
		}

		public void UseTradeConfirm()
		{
			if (!CampingUsedData.ContainsKey("trade"))
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(7911, (Action<UnitSettingOption[]>)RequestServerCampingTrade, (Action<UnitSettingOption[]>)UseTentCancel, (UnitSettingOption[])null);
			}
			else
			{
				RequestServerCampingTrade();
			}
		}

		private void CB_TownCamping(UnitSettingOption[] unitSettingOption = null)
		{
			RequestServerTownCamping();
		}

		public void EnterTownCamping()
		{
			BR.GSceneMgr.ShowConfirmCacelMsg(7918, (Action<UnitSettingOption[]>)CB_TownCamping, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		private EventWaiter<CampingEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<CampingEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<CampingEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerCamping>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(2);
			eventWaiter.OnInterrupted = delegate(CampingEvent evt)
			{
				CampingRpcErrorEventArgs campingRpcErrorEventArgs = (CampingRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(campingRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private CampingException RpcErrorToException(CampingRpcErrno errno)
		{
			if (errno == CampingRpcErrno.CooldownNotOver)
			{
				return new CampingException(16);
			}
			return new CampingException(17, errno);
		}

		public void OpenCampMonitor()
		{
			UpdateCampMonitor(3);
			panelCampMonitor.gameObject.SetGoActive(bActive: true);
		}

		private void UpdateCampMonitor(int order, params object[] list)
		{
			if (panelCampMonitor == null)
			{
				panelCampMonitor = BR.GCorePanelMgr.GetPanel<PanelCampMonitor>("panel_camp_monitor");
			}
			switch (order)
			{
			case 2:
				panelCampMonitor.UpdateRoleInteraction(GetStorageCampingGiftList());
				break;
			case 1:
				panelCampMonitor.ShowRoleInteraction(list[0].ToString(), GetStorageCampingGiftList());
				break;
			case 3:
				panelCampMonitor.ShowInformation();
				break;
			case 4:
				panelCampMonitor.RoleFriendship = Convert.ToInt32(list[0]);
				break;
			case 5:
				panelCampMonitor.CloseCampMonitor();
				break;
			}
		}

		private void OpenShop(int id)
		{
			BR.GCorePanelMgr.LaunchPanel("panel_shop", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, id);
		}
	}
}
