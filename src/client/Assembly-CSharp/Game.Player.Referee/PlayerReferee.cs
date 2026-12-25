using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Extension;
using Game.Core.Player;
using Game.Player.Role;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Referee
{
	public sealed class PlayerReferee : PlayerBase<PlayerReferee>
	{
		private float _timestamp;

		public RefereeInfo referral;

		public List<RefereeInfo> referee;

		public List<RefereeInfo> applys;

		public int removeRefereeCD;

		public int removeReferralCD;

		public EventDispatcher<RefereeEvent> Event { get; private set; }

		public bool IsSyncReady => Time.realtimeSinceStartup - _timestamp >= 300f;

		private void Awake()
		{
			Event = new EventDispatcher<RefereeEvent>();
			_timestamp -= 300f;
		}

		public void OnClientCmdReceived(RefereeRpcClientCmd cmd, List<int> intargs, List<string> strargs1, List<string> strargs2)
		{
			if (BR.GDeveLog)
			{
				Log.Info("========== Referee cmd received:{0}===========", cmd);
			}
			switch (cmd)
			{
			case RefereeRpcClientCmd.sync_referee:
				SyncRefereeDataReply(intargs, strargs1, strargs2);
				break;
			case RefereeRpcClientCmd.sync_referral:
				SyncReferralDataReply(intargs, strargs1, strargs2);
				break;
			case RefereeRpcClientCmd.sync:
				Event.Dispatch(256, new RefereeEvent());
				break;
			case RefereeRpcClientCmd.reward:
				Event.Dispatch(4, new RefereeEvent());
				break;
			case RefereeRpcClientCmd.error:
			{
				if (intargs.Count < 1)
				{
					break;
				}
				Log.Info("referee reply error:{0}", IListExtension.ToString(intargs));
				int num = Convert.ToInt32(intargs[0]);
				List<string> list = new List<string>();
				if (num == 2001411)
				{
					if (intargs.Count > 1)
					{
						string item = Math.Ceiling((double)(intargs[1] / 3600)).ToString();
						list.Add(item);
					}
				}
				else if (intargs.Count > 1)
				{
					for (int i = 1; i < intargs.Count; i++)
					{
						list.Add(intargs[i].ToString());
					}
				}
				BR.GSceneMgr.ShowConfirmMsg(num, null, UnitSettingOption.TextFormatParam(list.ToArray()));
				Event.Dispatch(2, new RefereeEvent());
				break;
			}
			}
		}

		private void SyncRefereeDataReply(List<int> intargs, List<string> strargs1, List<string> strargs2)
		{
			if (strargs1.Count != strargs2.Count)
			{
				return;
			}
			removeRefereeCD = intargs[0];
			referee = new List<RefereeInfo>();
			applys = new List<RefereeInfo>();
			if (BR.GDeveLog)
			{
				Log.Info("========== Referee ===========");
			}
			for (int i = 0; i < strargs1.Count; i++)
			{
				string text = strargs2[i];
				string json = strargs1[i];
				RefereeInfo refereeInfo = new RefereeInfo();
				if (!JsonSerializationUtil.DeserializeObject(json, ref refereeInfo.PlayerInfo))
				{
					Log.Error("SyncRefereeDataReply deserialize error");
					continue;
				}
				RoleData roleData = new RoleData();
				roleData.SetMobRole(refereeInfo.PlayerInfo.rid, refereeInfo.PlayerInfo.rlv);
				refereeInfo.PlayerInfo.helper = roleData;
				refereeInfo.state = text;
				if (text == "apply")
				{
					applys.Add(refereeInfo);
					Log.Info("applys: " + refereeInfo.PlayerInfo.playername + "=>" + refereeInfo.PlayerInfo.alv + "<br/>");
					continue;
				}
				int num = Convert.ToInt32(text);
				if (num > refereeInfo.PlayerInfo.alv)
				{
					refereeInfo.PlayerInfo.alv = num;
				}
				referee.Add(refereeInfo);
				Log.Info("referee: " + refereeInfo.PlayerInfo.playername + "=>" + refereeInfo.PlayerInfo.alv + "=> state:" + refereeInfo.state);
			}
			if (BR.GDeveLog)
			{
				Log.Info("==============================");
			}
			Event.Dispatch(1, new RefereeEvent());
		}

		private void SyncReferralDataReply(List<int> intargs, List<string> strargs1, List<string> strargs2)
		{
			if (BR.GDeveLog)
			{
				Log.Info("========== Referral ===========");
			}
			if (strargs1.Count == 1 || strargs2.Count == 2)
			{
				removeReferralCD = intargs[0];
				RefereeInfo refereeInfo = new RefereeInfo();
				if (!JsonSerializationUtil.DeserializeObject(strargs1[0], ref refereeInfo.PlayerInfo))
				{
					Log.Error("SyncReferralDataReply deserialize error");
					return;
				}
				RoleData roleData = new RoleData();
				roleData.SetMobRole(refereeInfo.PlayerInfo.rid, refereeInfo.PlayerInfo.rlv);
				refereeInfo.PlayerInfo.helper = roleData;
				refereeInfo.state = strargs2[0];
				refereeInfo.rank = strargs2[1];
				referral = refereeInfo;
				Log.Info("referral: " + referral.PlayerInfo.playername + "=>" + referral.PlayerInfo.alv + "=>" + referral.state);
			}
			if (BR.GDeveLog)
			{
				Log.Info("==============================");
			}
			if (referral != null && strargs1.Count == 0)
			{
				referral = null;
				Event.Dispatch(5, new RefereeEvent());
			}
			Event.Dispatch(3, new RefereeEvent());
		}

		public void RequestServerRefereeDataSync()
		{
			_timestamp = Time.realtimeSinceStartup;
			ServerRpc.PlayerRefereeServerCmd(272, null, null);
		}

		public void RequestServerRefereeApply(string name)
		{
			List<string> list = new List<string>();
			list.Add(name);
			ServerRpc.PlayerRefereeServerCmd(337, null, list);
		}

		public void RequestServerRefereeAccept(string uid)
		{
			List<string> list = new List<string>();
			list.Add(uid);
			ServerRpc.PlayerRefereeServerCmd(339, null, list);
		}

		public void RequestServerRefereeReject(string uid)
		{
			List<string> list = new List<string>();
			list.Add(uid);
			ServerRpc.PlayerRefereeServerCmd(340, null, list);
		}

		public void RequestServerRefereeRemove(string uid)
		{
			List<string> list = new List<string>();
			list.Add(uid);
			ServerRpc.PlayerRefereeServerCmd(341, null, list);
		}

		public void RequestServerReferralRemove()
		{
			ServerRpc.PlayerRefereeServerCmd(344, null, null);
		}

		public void RequestServerRefereeCancel(string uid)
		{
			ServerRpc.PlayerRefereeServerCmd(342, null, null);
		}

		public void RequestServerRefereeRewards()
		{
			ServerRpc.PlayerRefereeServerCmd(343, null, null);
		}

		private EventWaiter<RefereeEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<RefereeEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<RefereeEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerReferee>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(2);
			eventWaiter.OnInterrupted = delegate(RefereeEvent evt)
			{
				RefereeRpcErrorEventArgs refereeRpcErrorEventArgs = (RefereeRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(refereeRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private RefereeException RpcErrorToException(RefereeRpcErrno errno)
		{
			if (errno == RefereeRpcErrno.CooldownNotOver)
			{
				return new RefereeException(16);
			}
			return new RefereeException(17, errno);
		}
	}
}
