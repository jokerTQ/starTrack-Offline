using System;
using System.Collections.Generic;
using Dungeon2;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Extension;
using Game.Core.Player;
using Game.Core.Scene;
using Game.Player.Airship;
using Game.Player.Backpack;
using Game.Player.Dungeon.Handler;
using Game.Player.General;
using Game.Player.Role;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Dungeon
{
	public class PlayerDungeon : PlayerBase<PlayerDungeon>
	{
		private EventDispatcher<PlayerDungeonEvent> _dispatcher = new EventDispatcher<PlayerDungeonEvent>();

		private InstanceListHolder _instanceListHolder;

		private RewardHolder _rewardHolder;

		private SalvageHolder _salvageHolder;

		private RpcHandleFactory _factory;

		private BattleRequest _battleReq;

		private bool _isReconnect;

		private int _sceneFloorStatusFlag;

		private bool _waitCheckSkillIdRPC;

		private bool _waitAddSkillIdRPC;

		public BattleRequest BattleReq
		{
			get
			{
				if (_battleReq == null)
				{
					_battleReq = new BattleRequest();
				}
				return _battleReq;
			}
			set
			{
				_battleReq = value;
			}
		}

		public bool InteractTriggerCached { get; set; }

		public EventDispatcher<PlayerDungeonEvent> Dispatcher => _dispatcher;

		public int NowInteractBreakBoxMobUid { get; set; }

		public bool IsInGame { get; set; }

		public bool IsMobMove { get; set; }

		public int SceneFloorStatusFlag
		{
			get
			{
				return _sceneFloorStatusFlag;
			}
			set
			{
				_sceneFloorStatusFlag = value;
				Debug.Log("Set SceneFloorStatusFlag:" + value);
			}
		}

		public int CurInstance { get; set; }

		public bool IsReconnect
		{
			get
			{
				return _isReconnect;
			}
			set
			{
				_isReconnect = value;
			}
		}

		public int NowFloorIndex => SectionFloorInfo.FloorId;

		public int TransportSourceUid { get; set; }

		public InstanceListHolder InstanceListHolder
		{
			get
			{
				if (_instanceListHolder == null)
				{
					_instanceListHolder = new InstanceListHolder();
				}
				return _instanceListHolder;
			}
		}

		public RewardHolder RewardHolder
		{
			get
			{
				if (_rewardHolder == null)
				{
					_rewardHolder = new RewardHolder();
				}
				return _rewardHolder;
			}
		}

		public SalvageHolder SalvageHolder
		{
			get
			{
				if (_salvageHolder == null)
				{
					_salvageHolder = new SalvageHolder();
				}
				return _salvageHolder;
			}
		}

		public SectionFloorInfo SectionFloorInfo { get; set; }

		public SectionFloorInfo NewSectionFloorInfo { get; set; }

		public bool WaitCheckSkillIdRPC
		{
			get
			{
				return _waitCheckSkillIdRPC;
			}
			set
			{
				_waitCheckSkillIdRPC = value;
			}
		}

		public bool WaitAddSkillIdRPC
		{
			get
			{
				return _waitAddSkillIdRPC;
			}
			set
			{
				_waitAddSkillIdRPC = value;
			}
		}

		public static void RpcLog(int cmd, List<int> intargs, List<string> strargs)
		{
			Debug.Log($"receive dungeon server rpc:{cmd} ; {IListExtension.ToString(intargs)} ; {IListExtension.ToString(strargs)}");
		}

		public static void SyncTime()
		{
			SingletonBase<PlayerDungeon>.Instance.SendTimeCtrlRpc(259, null, null);
		}

		public static void AddListener(int event_type, Action<PlayerDungeonEvent> cb)
		{
			SingletonBase<PlayerDungeon>.Instance.Dispatcher.AddNotExistListener(event_type, cb);
		}

		public static void RemoveListener(int event_type, Action<PlayerDungeonEvent> cb)
		{
			SingletonBase<PlayerDungeon>.Instance.Dispatcher.RemoveExistListener(event_type, cb);
		}

		public static bool HasListener(int event_type, Action<PlayerDungeonEvent> cb)
		{
			return SingletonBase<PlayerDungeon>.Instance.Dispatcher.HasListener(event_type, cb);
		}

		public static void Dispatch(int type, PlayerDungeonEvent evt = null)
		{
			SingletonBase<PlayerDungeon>.Instance.Dispatcher.Dispatch(type, (evt != null) ? evt : PlayerDungeonEvent.EMPTY);
		}

		public static void OnEnterDungeonGame(PlayerDungeonEvent evt)
		{
			RemoveListener(2, OnEnterDungeonGame);
			if (evt.Code == 0)
			{
				SingletonBase<SceneManager>.Instance.SwitchScene("dungeon2", 1f);
			}
		}

		public static void OnExitDungeonGame(PlayerDungeonEvent evt)
		{
			RemoveListener(5, OnExitDungeonGame);
			if (evt.Code == 0)
			{
				SingletonBase<PlayerDungeon>.Instance.IsInGame = false;
				SingletonBase<SceneManager>.Instance.SwitchScene("exploration");
			}
		}

		public static void CheckGoToNextFloor()
		{
			if (SingletonBase<PlayerDungeon>.Instance.NewSectionFloorInfo != SectionFloorInfo.Empty)
			{
				SingletonBase<SceneManager>.Instance.SwitchScene("dungeon_between", showLoading: true, 0.5f, useUnloadOnUsed: false);
			}
		}

		public void ChangeStageInfo()
		{
			if (NewSectionFloorInfo != SectionFloorInfo.Empty)
			{
				SectionFloorInfo = NewSectionFloorInfo;
				NewSectionFloorInfo = SectionFloorInfo.Empty;
			}
			else
			{
				Log.Error("New stage info is null, doesn't excute change");
			}
		}

		public string GetDgnUid()
		{
			return $"dgn_{SingletonBase<PlayerGeneral>.Instance.Uid}";
		}

		public string GetNowFloorName()
		{
			return SectionFloorInfo.FloorName;
		}

		public void BeginTrigger()
		{
			SendRpcRequest(22, null, null);
		}

		public void EnterGame(int instance_id, int sectionId)
		{
			if (instance_id == 0 || sectionId == 0)
			{
				Log.Warn("Enter dungeon not valid :{0}-{1}", instance_id, sectionId);
			}
			else
			{
				if (SingletonBase<PlayerAirship>.Instance.CheckPassengerCountStatus(overflow: true, showMsg: true))
				{
					return;
				}
				if (SingletonBase<PlayerBackpack>.Instance.IsAnyBackpackFull())
				{
					BR.GSceneMgr.ShowConfirmMsg(80, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				else if (!SingletonBase<PlayerRole>.Instance.IsRoleOverflow(showMsg: true) && !SingletonBase<PlayerBackpack>.Instance.CheckDungeonBackpackFull(null))
				{
					AddListener(2, OnEnterDungeonGame);
					SendRpcRequest(0, new List<int> { instance_id, sectionId }, null);
					if (!InstanceListHolder.HasList(instance_id))
					{
						GetInstanceList(instance_id);
					}
				}
			}
		}

		public void ExitGame()
		{
			if (!HasListener(5, OnExitDungeonGame))
			{
				AddListener(5, OnExitDungeonGame);
			}
			SendRpcRequest(5, new List<int>(), new List<string>());
		}

		public void ReplyGameStart(bool isReconnect)
		{
			SendRpcRequest(18, new List<int> { isReconnect ? 1 : 0 }, null);
		}

		public void TriggerInteractCache()
		{
			SendRpcRequest(24, null, null);
		}

		public void GetInstanceList(int instance_id)
		{
			SendRpcRequest(6, new List<int> { instance_id }, null);
		}

		public void Interact(int x, int y, int unitType, string uid, params string[] args)
		{
			if (RewardHolder.HasReward())
			{
				return;
			}
			DebugTool.Log("================== Interact:{0}", uid);
			string[] array = uid.Split('_');
			int num = array.Length;
			int num2 = 4;
			if (num > 1)
			{
				uid = array[0];
				num2 = int.Parse(array[1]);
				DebugTool.Log("================== Interact:{0} spType:{1}", uid, num2);
			}
			else
			{
				if (num != 1)
				{
					DebugTool.LogError("================== Interact: uid{0} format error", uid);
					return;
				}
				uid = array[0];
				DebugTool.Log("================== Interact:{0} default spType:{1}", uid, num2);
			}
			SendRpcRequest(2, new List<int>
			{
				int.Parse(uid),
				unitType,
				x,
				y,
				num2
			}, new List<string>(args));
		}

		public void Interact(int x, int y, int unitType, List<string> uids, params string[] args)
		{
			if (!RewardHolder.HasReward())
			{
				for (int i = 0; i < uids.Count; i++)
				{
					Interact(x, y, unitType, uids[i], args);
				}
			}
		}

		public void Retreat()
		{
			SendRpcRequest(7, new List<int>(), new List<string>());
		}

		public void SendSimpleBattleCmd(int simpleBattleCmd, List<string> strargs = null)
		{
			SendRpcRequest(19, new List<int> { simpleBattleCmd }, strargs);
		}

		public void SendTimeCtrlRpc(int timeCmd, List<int> intargs, List<string> strargs)
		{
			List<int> list = new List<int>();
			list.Add(timeCmd);
			if (intargs != null)
			{
				list.AddRange(intargs);
			}
			SendRpcRequest(21, list, strargs);
		}

		public void Tick()
		{
			SendRpcRequest(17, null, null);
		}

		public void UseItem(string uid, int slotId, int itemId, int mount)
		{
			SendRpcRequest(8, new List<int> { slotId, itemId, mount }, new List<string> { uid });
		}

		public void UseSkill(int skillId, string casterUid, List<string> castees)
		{
			List<List<string>> list = new List<List<string>>();
			list.Add(new List<string> { casterUid });
			list.Add(castees);
			string item = JsonConvert.SerializeObject(list);
			SendRpcRequest(16, new List<int> { skillId }, new List<string> { item });
		}

		public void Reconnect()
		{
			AddListener(2, OnEnterDungeonGame);
			SendRpcRequest(20, null, null);
		}

		public void TeamOrderModify(List<int> newOrder)
		{
			SendRpcRequest(23, newOrder, null);
		}

		public void SendWipeOut(int ticketId)
		{
			int selectInstance = SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectInstance;
			int selectSection = SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection;
			SendRpcRequest(25, new List<int> { selectInstance, selectSection, ticketId }, null);
		}

		public void AddSkillId(int salvageId, int skillId)
		{
			if (!WaitAddSkillIdRPC)
			{
				SendRpcRequest(32, new List<int> { salvageId, skillId }, null);
				WaitAddSkillIdRPC = true;
			}
		}

		public void GetNowChooseSkillId()
		{
			if (!WaitCheckSkillIdRPC)
			{
				SendRpcRequest(33, null, null);
				WaitCheckSkillIdRPC = true;
			}
		}

		private void SendRpcRequest(int cmd, List<int> intargs, List<string> strargs)
		{
			ServerRpc.PlayerDungeonServerCmd(cmd, intargs, strargs);
		}

		private void Awake()
		{
			SectionFloorInfo = SectionFloorInfo.Empty;
			NewSectionFloorInfo = SectionFloorInfo.Empty;
			_factory = new RpcHandleFactory();
			_factory.Init();
			TransportSourceUid = 0;
			NowInteractBreakBoxMobUid = -1;
		}

		public void ReceiveServerRpc(int cmd, List<int> intargs, List<string> strargs)
		{
			IRpcHandler handler = _factory.GetHandler(cmd);
			handler.Handle(cmd, intargs, strargs);
		}
	}
}
