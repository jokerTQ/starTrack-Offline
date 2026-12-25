using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Design;
using Game.Player.Role;
using TitanStack;
using TitanUtil;

namespace Game.Player.Expedition
{
	public sealed class PlayerExpedition : PlayerBase<PlayerExpedition>
	{
		public Dictionary<uint, Expedition> Tasks;

		public Dictionary<uint, List<uint>> PermitList;

		public bool WaitingList;

		public EventDispatcher<ExpeditionEvent> Event { get; private set; }

		private void Awake()
		{
			Event = new EventDispatcher<ExpeditionEvent>();
			Tasks = new Dictionary<uint, Expedition>();
			PermitList = new Dictionary<uint, List<uint>>();
			WaitingList = false;
		}

		private void OnDestroy()
		{
			PermitList.Clear();
		}

		private int GetUnixTimestamp()
		{
			return (int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
		}

		public int GetLuckByUIDList(int eid, List<string> uidList)
		{
			R_DesignExpeditionRow row = RTDesignUtil.ExpeditionForm.GetRow(eid);
			int num = 0;
			if (row.LockMode == 1)
			{
				for (int i = 0; i < uidList.Count; i++)
				{
					string uid = uidList[i];
					RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(uid);
					if (role.luck > num)
					{
						num = role.luck;
					}
				}
			}
			else
			{
				for (int j = 0; j < uidList.Count; j++)
				{
					string uid2 = uidList[j];
					num += SingletonBase<PlayerRole>.Instance.GetRole(uid2).luck;
				}
			}
			return num;
		}

		public void UpdatePermitData(int sectionID)
		{
			if (PermitList.Count != 0 && R_DesignExpeditionForm.SectionMap.ContainsKey(sectionID))
			{
				int num = R_DesignExpeditionForm.SectionMap[sectionID][0];
				R_DesignExpeditionRow row = RTDesignUtil.ExpeditionForm.GetRow(num);
				if (!PermitList.ContainsKey((uint)row.WorldID))
				{
					PermitList[(uint)row.WorldID] = new List<uint>();
				}
				PermitList[(uint)row.WorldID].Add((uint)num);
			}
		}

		public void OnClientCmdReceived(ExpeditionRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case ExpeditionRpcClientCmd.sync:
				if (strargs.Count > 0)
				{
					if (strargs[0] == "[]")
					{
						Event.Dispatch(1, new ExpeditionEvent());
						break;
					}
					Dictionary<uint, Expedition> obj = new Dictionary<uint, Expedition>();
					if (!JsonSerializationUtil.DeserializeObject(strargs[0], ref obj, new LuaTableConverter()))
					{
						Event.Dispatch(1, new ExpeditionEvent());
						break;
					}
					Tasks = obj;
					using (Dictionary<uint, Expedition>.Enumerator enumerator = obj.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.Value.LeftTime == -1)
							{
								enumerator.Current.Value.EndTime = -1;
							}
							else
							{
								enumerator.Current.Value.EndTime = GetUnixTimestamp() + enumerator.Current.Value.LeftTime;
							}
						}
					}
				}
				Event.Dispatch(1, new ExpeditionEvent());
				break;
			case ExpeditionRpcClientCmd.start:
			{
				Log.Info("===== Expedition start {0} =====", intargs[0]);
				Expedition obj2 = null;
				if (JsonSerializationUtil.DeserializeObject(strargs[0], ref obj2))
				{
					Log.Info("===== Expedition ..... sid:{0}/LeftTime:{1}", intargs[0], obj2.LeftTime);
					obj2.EndTime = GetUnixTimestamp() + obj2.LeftTime;
					if (Tasks.ContainsKey(intargs[0]))
					{
						Tasks[intargs[0]] = obj2;
					}
					else
					{
						Tasks.Add(intargs[0], obj2);
					}
					Event.Dispatch(5, new ExpeditionEvent());
				}
				break;
			}
			case ExpeditionRpcClientCmd.cancel:
				Log.Info("===== Expedition finish ===== sid:{0} =====", intargs[0]);
				Tasks[intargs[0]].EndTime = -1;
				Event.Dispatch(7, new ExpeditionEvent());
				break;
			case ExpeditionRpcClientCmd.get:
			{
				Log.Info("===== Expedition get (sid = {0}) =====", strargs[0]);
				if (intargs.Count == 1)
				{
					Log.Info("===== lefttime = {0} =====", intargs[0]);
					Tasks[uint.Parse(strargs[0])].EndTime = GetUnixTimestamp() + (int)intargs[0];
					BR.GSceneMgr.ShowConfirmMsg(7101, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					break;
				}
				Tasks[uint.Parse(strargs[0])].EndTime = -1;
				List<uint> list = new List<uint>();
				List<uint> list2 = new List<uint>();
				for (int i = 6; i < 10; i++)
				{
					list.Add(intargs[i]);
				}
				for (int j = 10; j < intargs.Count; j++)
				{
					list2.Add(intargs[j]);
				}
				ExpeditionGetEventArgs expeditionGetEventArgs = new ExpeditionGetEventArgs();
				expeditionGetEventArgs.SID = uint.Parse(strargs[0]);
				expeditionGetEventArgs.EID = intargs[0];
				expeditionGetEventArgs.LV = intargs[1];
				expeditionGetEventArgs.LUCK = intargs[2];
				expeditionGetEventArgs.CRate = intargs[3];
				expeditionGetEventArgs.EXP = intargs[4];
				expeditionGetEventArgs.SuccessMode = intargs[5];
				expeditionGetEventArgs.GetDatas = list;
				expeditionGetEventArgs.RewardDatas = list2;
				ExpeditionEvent evt = new ExpeditionEvent(expeditionGetEventArgs);
				Event.Dispatch(6, evt);
				break;
			}
			case ExpeditionRpcClientCmd.allList:
			{
				int count = intargs.Count;
				List<uint> obj3 = null;
				for (int k = 0; k < count; k++)
				{
					Log.Info("===== Expedition .allList: key = {0}", intargs[k]);
					Log.Info("{0}", strargs[k]);
					if (!JsonSerializationUtil.DeserializeObject(strargs[k], ref obj3))
					{
						Log.Error("ExpeditionRpcClientCmd.allList deserialize error");
						break;
					}
					obj3.Sort();
					PermitList[intargs[k]] = obj3;
				}
				WaitingList = false;
				Event.Dispatch(4, new ExpeditionEvent());
				break;
			}
			case ExpeditionRpcClientCmd.error:
				if (intargs.Count > 0)
				{
					Log.Warn("error code: {0}", intargs[0]);
				}
				if (strargs.Count > 0)
				{
					Log.Warn("error msg: {0}", strargs[0]);
				}
				Event.Dispatch(8, new ExpeditionEvent());
				break;
			}
		}

		public void RequestServerStart(uint sid, uint eID, bool useMira, bool useItem)
		{
			ServerRpc.PlayerExpeditionServerCmd(273u, new List<uint>
			{
				sid,
				eID,
				Convert.ToUInt16(useMira),
				Convert.ToUInt16(useItem)
			}, null);
		}

		public void RequestServerCancel(uint sid)
		{
			ServerRpc.PlayerExpeditionServerCmd(276u, new List<uint> { sid }, null);
		}

		public void RequestServerGet(uint sid)
		{
			ServerRpc.PlayerExpeditionServerCmd(275u, new List<uint> { sid }, null);
		}

		public void RequestServerAllList()
		{
			WaitingList = true;
			ServerRpc.PlayerExpeditionServerCmd(278u, null, null);
		}

		private EventWaiter<ExpeditionEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<ExpeditionEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<ExpeditionEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerExpedition>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(2);
			eventWaiter.OnInterrupted = delegate(ExpeditionEvent evt)
			{
				ExpeditionRpcErrorEventArgs expeditionRpcErrorEventArgs = (ExpeditionRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(expeditionRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		public void CheckPermitList()
		{
			RequestServerAllList();
		}

		public AsyncOpBase SendSyncCmd(float timeout)
		{
			ServerRpc.PlayerExpeditionServerCmd(272u, null, null);
			return WaitRpcEvents(timeout, 1);
		}

		private ExpeditionException RpcErrorToException(ExpeditionRpcErrno errno)
		{
			if (errno == ExpeditionRpcErrno.CooldownNotOver)
			{
				return new ExpeditionException(16);
			}
			return new ExpeditionException(17, errno);
		}
	}
}
