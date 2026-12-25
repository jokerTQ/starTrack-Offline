using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Player.Backpack;
using Game.Player.Common;
using Game.Player.Role;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;

namespace Game.Player.Orbment
{
	public sealed class PlayerOrbment : PlayerBase<PlayerOrbment>
	{
		[JsonObject(MemberSerialization.OptIn)]
		private sealed class OrbmentSyncData
		{
			[JsonConverter(typeof(LuaTableConverter))]
			[JsonProperty("orbments")]
			public Dictionary<string, Orbment> orbments;
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class OrbmentUpdateData
		{
			[JsonProperty("uid")]
			public string uid;

			[JsonProperty("orbment")]
			public Orbment orbment;
		}

		private Dictionary<string, Orbment> _orbments;

		private DataSegment<OrbmentSyncData> _syncDataSegment;

		public EventDispatcher<OrbmentEvent> Event { get; private set; }

		public bool HasOrbment(string uid)
		{
			return _orbments.ContainsKey(uid);
		}

		public Orbment GetOrbment(string uid)
		{
			return _orbments[uid];
		}

		public void TestOrbment(string uid)
		{
			if (!HasOrbment(uid))
			{
				throw new OrbmentException(16, uid);
			}
		}

		public void TestOrbmentRole(string uid)
		{
			if (!SingletonBase<PlayerRole>.Instance.HasRole(uid))
			{
				throw new OrbmentException(1, uid);
			}
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(uid);
			if (role.NonRegular)
			{
				throw new OrbmentException(2, uid);
			}
			TestOrbment(uid);
		}

		public void TestUpgradeQuartz(Quartz quartz)
		{
			quartz.TestUpgrade();
		}

		public void TestUnlockSlot(string uid, int slot)
		{
			TestOrbmentRole(uid);
			Orbment orbment = GetOrbment(uid);
			orbment.TestUnlockSlot(slot);
		}

		public void TestUpgradeSlot(string uid, int slot)
		{
			TestOrbmentRole(uid);
			Orbment orbment = GetOrbment(uid);
			orbment.TestUpgradeSlot(slot);
		}

		public void OnClientCmdReceived(OrbmentRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case OrbmentRpcClientCmd.Sync:
				HandleSyncCmd(intargs, strargs);
				break;
			case OrbmentRpcClientCmd.Create:
				HandleCreateCmd(intargs, strargs);
				break;
			case OrbmentRpcClientCmd.Remove:
				HandleRemoveCmd(intargs, strargs);
				break;
			case OrbmentRpcClientCmd.InsertQuartz:
				HandleInsertQuartzCmd(intargs, strargs);
				break;
			case OrbmentRpcClientCmd.RemoveQuartz:
				HandleRemoveQuartzCmd(intargs, strargs);
				break;
			case OrbmentRpcClientCmd.UpdateMasterQuartzXp:
				HandleUpdateMasterQuartzXpCmd(intargs, strargs);
				break;
			case OrbmentRpcClientCmd.UpgradeQuartz:
				HandleUpgradeQuartzCmd(intargs, strargs);
				break;
			case OrbmentRpcClientCmd.UnlockSlot:
				HandleUnlockSlotCmd(intargs, strargs);
				break;
			case OrbmentRpcClientCmd.UpgradeSlot:
				HandleUpgradeSlotCmd(intargs, strargs);
				break;
			case OrbmentRpcClientCmd.Error:
				HandleErrorCmd(intargs, strargs);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		public void SendSyncCmd()
		{
			ServerRpc.PlayerOrbmentServerCmd(256u, null, null);
		}

		public EventWaiter<OrbmentEvent> SendSyncCmd(float timeout)
		{
			SendSyncCmd();
			return WaitRpcEvents(timeout, 1);
		}

		public void SendInsertQuartzCmd(string uid, int slot, Quartz quartz)
		{
			TestOrbmentRole(uid);
			Orbment orbment = GetOrbment(uid);
			if (slot == 0)
			{
				orbment.TestInsertMasterQuartz(quartz);
			}
			else
			{
				orbment.TestInsertQuartz(slot, quartz);
			}
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			list.Add((uint)SingletonBase<PlayerBackpack>.Instance.ClientBackpackTypeTransferToBackpackType((ClientBackpackType)quartz.Item.CbpType));
			list.Add((uint)quartz.Item.SlotId);
			List<string> list2 = new List<string>();
			list2.Add(uid);
			List<string> p = list2;
			ServerRpc.PlayerOrbmentServerCmd(272u, list, p);
		}

		public EventWaiter<OrbmentEvent> SendInsertQuartzCmd(string uid, int slot, Quartz quartz, float timeout)
		{
			SendInsertQuartzCmd(uid, slot, quartz);
			return WaitRpcEvents(timeout, 4);
		}

		public void SendRemoveQuartzCmd(string uid, int slot)
		{
			TestOrbmentRole(uid);
			Orbment orbment = GetOrbment(uid);
			if (slot == 0)
			{
				orbment.TestRemoveMasterQuartz();
			}
			else
			{
				orbment.TestRemoveQuartz(slot);
			}
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			List<uint> p = list;
			List<string> list2 = new List<string>();
			list2.Add(uid);
			List<string> p2 = list2;
			ServerRpc.PlayerOrbmentServerCmd(273u, p, p2);
		}

		public EventWaiter<OrbmentEvent> SendRemoveQuartzCmd(string uid, int slot, float timeout)
		{
			SendRemoveQuartzCmd(uid, slot);
			return WaitRpcEvents(timeout, 5);
		}

		public void SendUpgradeQuartzCmd(Quartz quartz)
		{
			SendUpgradeQuartzCmd(null, 0, quartz);
		}

		public void SendUpgradeQuartzCmd(string uid, int slot, Quartz quartz)
		{
			bool flag = !string.IsNullOrEmpty(uid);
			if (flag)
			{
				TestOrbmentRole(uid);
			}
			TestUpgradeQuartz(quartz);
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			list.Add((uint)SingletonBase<PlayerBackpack>.Instance.ClientBackpackTypeTransferToBackpackType((ClientBackpackType)quartz.Item.CbpType));
			list.Add((uint)quartz.Item.SlotId);
			List<string> list2 = new List<string>();
			if (flag)
			{
				list2.Add(uid);
			}
			ServerRpc.PlayerOrbmentServerCmd(274u, list, list2);
		}

		public EventWaiter<OrbmentEvent> SendUpgradeQuartzCmd(Quartz quartz, float timeout)
		{
			SendUpgradeQuartzCmd(quartz);
			return WaitRpcEvents(timeout, 7);
		}

		public EventWaiter<OrbmentEvent> SendUpgradeQuartzCmd(string uid, int slot, Quartz quartz, float timeout)
		{
			SendUpgradeQuartzCmd(uid, slot, quartz);
			return WaitRpcEvents(timeout, 7);
		}

		public void SendUnlockSlotCmd(string uid, int slot)
		{
			TestUnlockSlot(uid, slot);
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			List<uint> p = list;
			List<string> list2 = new List<string>();
			list2.Add(uid);
			List<string> p2 = list2;
			ServerRpc.PlayerOrbmentServerCmd(288u, p, p2);
		}

		public EventWaiter<OrbmentEvent> SendUnlockSlotCmd(string uid, int slot, float timeout)
		{
			SendUnlockSlotCmd(uid, slot);
			return WaitRpcEvents(timeout, 8);
		}

		public void SendUpgradeSlotCmd(string uid, int slot)
		{
			TestUpgradeSlot(uid, slot);
			List<uint> list = new List<uint>();
			list.Add((uint)slot);
			List<uint> p = list;
			List<string> list2 = new List<string>();
			list2.Add(uid);
			List<string> p2 = list2;
			ServerRpc.PlayerOrbmentServerCmd(289u, p, p2);
		}

		public EventWaiter<OrbmentEvent> SendUpgradeSlotCmd(string uid, int slot, float timeout)
		{
			SendUpgradeSlotCmd(uid, slot);
			return WaitRpcEvents(timeout, 9);
		}

		private void HandleSyncCmd(List<uint> intargs, List<string> strargs)
		{
			string segment = strargs[0];
			if (_syncDataSegment == null)
			{
				_syncDataSegment = new DataSegment<OrbmentSyncData>();
			}
			_syncDataSegment.Recover(segment);
			if (_syncDataSegment.IsRecovered)
			{
				SetOrbments(_syncDataSegment.Data.orbments);
				_syncDataSegment = null;
				RaiseOrbmentSyncedEvent();
			}
		}

		private void HandleCreateCmd(List<uint> intargs, List<string> strargs)
		{
			string json = strargs[0];
			OrbmentUpdateData obj = null;
			if (JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				AddOrbment(obj.uid, obj.orbment);
				RaiseOrbmentCreatedEvent(obj.uid);
				obj.orbment = null;
				obj = null;
			}
		}

		private void HandleRemoveCmd(List<uint> intargs, List<string> strargs)
		{
			string uid = strargs[0];
			if (HasOrbment(uid))
			{
				DelOrbment(uid);
				RaiseOrbmentRemovedEvent(uid);
			}
		}

		private void HandleInsertQuartzCmd(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			int slotId = (int)intargs[1];
			string uid = strargs[0];
			if (!HasOrbment(uid))
			{
				return;
			}
			Quartz quartzByBackpackSlotId = OrbmentUtil.GetQuartzByBackpackSlotId(ClientBackpackType.Quartz, slotId);
			if (quartzByBackpackSlotId != null)
			{
				Orbment orbment = GetOrbment(uid);
				if (num == 0)
				{
					orbment.InsertMasterQuartz(quartzByBackpackSlotId);
				}
				else
				{
					orbment.InsertQuartz(num, quartzByBackpackSlotId);
				}
				RaiseOrbmentQuartzInsertedEvent(uid, orbment, num, quartzByBackpackSlotId);
			}
		}

		private void HandleRemoveQuartzCmd(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			string uid = strargs[0];
			if (HasOrbment(uid))
			{
				Orbment orbment = GetOrbment(uid);
				Quartz quartz = null;
				quartz = ((num != 0) ? orbment.RemoveQuartz(num) : orbment.RemoveMasterQuartz());
				RaiseOrbmentQuartzRemovedEvent(uid, orbment, num, quartz);
			}
		}

		private void HandleUpdateMasterQuartzXpCmd(List<uint> intargs, List<string> strargs)
		{
			int xp = (int)intargs[0];
			string uid = strargs[0];
			if (HasOrbment(uid))
			{
				Orbment orbment = GetOrbment(uid);
				if (orbment.HasMasterQuartz())
				{
					Quartz masterQuartz = orbment.GetMasterQuartz();
					masterQuartz.Xp = xp;
					RaiseOrbmentMasterQuartzXpUpdatedEvent(uid, orbment, masterQuartz);
				}
			}
		}

		private void HandleUpgradeQuartzCmd(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			BackpackType bp = (BackpackType)intargs[1];
			ClientBackpackType clientBackpackType = SingletonBase<PlayerBackpack>.Instance.BackpackTypeTransferToClientBackpackType(bp);
			int slotId = (int)intargs[2];
			string text = ((strargs.Count <= 0) ? null : strargs[0]);
			Orbment orbment = null;
			Quartz quartzByBackpackSlotId = OrbmentUtil.GetQuartzByBackpackSlotId(clientBackpackType, slotId);
			if (quartzByBackpackSlotId == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(text) && HasOrbment(text))
			{
				orbment = GetOrbment(text);
				if (num == 0)
				{
					orbment.RemoveMasterQuartz();
				}
				else
				{
					orbment.RemoveQuartz(num);
				}
				if (clientBackpackType == ClientBackpackType.Quartz)
				{
					if (num == 0)
					{
						orbment.InsertMasterQuartz(quartzByBackpackSlotId);
					}
					else
					{
						orbment.InsertQuartz(num, quartzByBackpackSlotId);
					}
				}
			}
			RaiseOrbmentQuartzUpgradedEvent(text, orbment, num, quartzByBackpackSlotId);
		}

		private void HandleUnlockSlotCmd(List<uint> intargs, List<string> strargs)
		{
			int slot = (int)intargs[0];
			string uid = strargs[0];
			if (HasOrbment(uid))
			{
				Orbment orbment = GetOrbment(uid);
				orbment.UnlockSlot(slot);
				RaiseOrbmentSlotUnlockedEvent(uid, orbment, slot);
			}
		}

		private void HandleUpgradeSlotCmd(List<uint> intargs, List<string> strargs)
		{
			int slot = (int)intargs[0];
			string uid = strargs[0];
			if (HasOrbment(uid))
			{
				Orbment orbment = GetOrbment(uid);
				orbment.UpgradeSlot(slot);
				RaiseOrbmentSlotUpgradedEvent(uid, orbment, slot);
			}
		}

		private void HandleErrorCmd(List<uint> intargs, List<string> strargs)
		{
			OrbmentRpcErrno errno = (OrbmentRpcErrno)intargs[0];
			OrbmentRpcErrorEventArgs orbmentRpcErrorEventArgs = new OrbmentRpcErrorEventArgs();
			orbmentRpcErrorEventArgs.Errno = errno;
			OrbmentEvent evt = new OrbmentEvent(orbmentRpcErrorEventArgs);
			Event.Dispatch(255, evt);
		}

		private EventWaiter<OrbmentEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<OrbmentEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<OrbmentEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerOrbment>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(255);
			eventWaiter.OnInterrupted = delegate(OrbmentEvent evt)
			{
				OrbmentRpcErrorEventArgs orbmentRpcErrorEventArgs = (OrbmentRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(orbmentRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private OrbmentException RpcErrorToException(OrbmentRpcErrno errno)
		{
			if (errno == OrbmentRpcErrno.CooldownNotOver)
			{
				return new OrbmentException(64);
			}
			return new OrbmentException(65, errno);
		}

		private void Awake()
		{
			SetOrbments(new Dictionary<string, Orbment>());
			Event = new EventDispatcher<OrbmentEvent>();
		}

		private void SetOrbments(Dictionary<string, Orbment> orbments)
		{
			_orbments = orbments;
		}

		private void AddOrbment(string uid, Orbment orbment)
		{
			if (HasOrbment(uid))
			{
				Log.Warn("Duplicate orbment '{0}' detected", uid);
			}
			_orbments[uid] = orbment;
		}

		private void DelOrbment(string uid)
		{
			if (HasOrbment(uid))
			{
				_orbments.Remove(uid);
			}
		}

		private void RaiseOrbmentSyncedEvent()
		{
			Event.Dispatch(1, new OrbmentEvent());
		}

		private void RaiseOrbmentCreatedEvent(string uid)
		{
			OrbmentCreatedEventArgs orbmentCreatedEventArgs = new OrbmentCreatedEventArgs();
			orbmentCreatedEventArgs.Uid = uid;
			OrbmentEvent evt = new OrbmentEvent(orbmentCreatedEventArgs);
			Event.Dispatch(2, evt);
		}

		private void RaiseOrbmentRemovedEvent(string uid)
		{
			OrbmentRemovedEventArgs orbmentRemovedEventArgs = new OrbmentRemovedEventArgs();
			orbmentRemovedEventArgs.Uid = uid;
			OrbmentEvent evt = new OrbmentEvent(orbmentRemovedEventArgs);
			Event.Dispatch(3, evt);
		}

		private void RaiseOrbmentQuartzInsertedEvent(string uid, Orbment orbment, int slot, Quartz quartz)
		{
			OrbmentQuartzInsertedEventArgs orbmentQuartzInsertedEventArgs = new OrbmentQuartzInsertedEventArgs();
			orbmentQuartzInsertedEventArgs.Uid = uid;
			orbmentQuartzInsertedEventArgs.Orbment = orbment;
			orbmentQuartzInsertedEventArgs.Slot = slot;
			orbmentQuartzInsertedEventArgs.Quartz = quartz;
			OrbmentEvent evt = new OrbmentEvent(orbmentQuartzInsertedEventArgs);
			Event.Dispatch(4, evt);
		}

		private void RaiseOrbmentQuartzRemovedEvent(string uid, Orbment orbment, int slot, Quartz quartz)
		{
			OrbmentQuartzRemovedEventArgs orbmentQuartzRemovedEventArgs = new OrbmentQuartzRemovedEventArgs();
			orbmentQuartzRemovedEventArgs.Uid = uid;
			orbmentQuartzRemovedEventArgs.Orbment = orbment;
			orbmentQuartzRemovedEventArgs.Slot = slot;
			orbmentQuartzRemovedEventArgs.RemovedQuartz = quartz;
			OrbmentEvent evt = new OrbmentEvent(orbmentQuartzRemovedEventArgs);
			Event.Dispatch(5, evt);
		}

		private void RaiseOrbmentMasterQuartzXpUpdatedEvent(string uid, Orbment orbment, Quartz quartz)
		{
			OrbmentMasterQuartzXpUpdatedEventArgs orbmentMasterQuartzXpUpdatedEventArgs = new OrbmentMasterQuartzXpUpdatedEventArgs();
			orbmentMasterQuartzXpUpdatedEventArgs.Uid = uid;
			orbmentMasterQuartzXpUpdatedEventArgs.Orbment = orbment;
			orbmentMasterQuartzXpUpdatedEventArgs.Quartz = quartz;
			OrbmentEvent evt = new OrbmentEvent(orbmentMasterQuartzXpUpdatedEventArgs);
			Event.Dispatch(6, evt);
		}

		private void RaiseOrbmentQuartzUpgradedEvent(string uid, Orbment orbment, int slot, Quartz quartz)
		{
			OrbmentQuartzUpgradedEventArgs orbmentQuartzUpgradedEventArgs = new OrbmentQuartzUpgradedEventArgs();
			orbmentQuartzUpgradedEventArgs.Uid = uid;
			orbmentQuartzUpgradedEventArgs.Orbment = orbment;
			orbmentQuartzUpgradedEventArgs.Slot = slot;
			orbmentQuartzUpgradedEventArgs.Quartz = quartz;
			OrbmentEvent evt = new OrbmentEvent(orbmentQuartzUpgradedEventArgs);
			Event.Dispatch(7, evt);
		}

		private void RaiseOrbmentSlotUnlockedEvent(string uid, Orbment orbment, int slot)
		{
			OrbmentSlotUnlockedEventArgs orbmentSlotUnlockedEventArgs = new OrbmentSlotUnlockedEventArgs();
			orbmentSlotUnlockedEventArgs.Uid = uid;
			orbmentSlotUnlockedEventArgs.Orbment = orbment;
			orbmentSlotUnlockedEventArgs.Slot = slot;
			OrbmentEvent evt = new OrbmentEvent(orbmentSlotUnlockedEventArgs);
			Event.Dispatch(8, evt);
		}

		private void RaiseOrbmentSlotUpgradedEvent(string uid, Orbment orbment, int slot)
		{
			OrbmentSlotUpgradedEventArgs orbmentSlotUpgradedEventArgs = new OrbmentSlotUpgradedEventArgs();
			orbmentSlotUpgradedEventArgs.Uid = uid;
			orbmentSlotUpgradedEventArgs.Orbment = orbment;
			orbmentSlotUpgradedEventArgs.Slot = slot;
			OrbmentEvent evt = new OrbmentEvent(orbmentSlotUpgradedEventArgs);
			Event.Dispatch(9, evt);
		}
	}
}
