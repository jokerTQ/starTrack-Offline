using System;
using System.Collections.Generic;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Core.Util;
using MovementEffects;
using Newtonsoft.Json;
using TitanUtil;
using UnityEngine;

namespace Game.Player.LoginBonus
{
	public sealed class PlayerLoginBonus : PlayerBase<PlayerLoginBonus>
	{
		public class LoginBonusData
		{
			public int DayCount;

			public int RewardDay;

			public int CountPerPage;

			public DateTime Start;

			public DateTime End;

			public bool Checked;
		}

		[JsonObject(MemberSerialization.OptIn)]
		public class LoginBonusSyncData
		{
			[JsonObject(MemberSerialization.OptIn)]
			public class GroupInfo
			{
				[JsonProperty("group")]
				public int group { get; set; }

				[JsonProperty("day_count")]
				public int day { get; set; }

				[JsonProperty("duration_s")]
				public int start { get; set; }

				[JsonProperty("duration_e")]
				public int end { get; set; }

				[JsonProperty("reward_day")]
				public int rDay { get; set; }

				[JsonProperty("checked")]
				public int check { get; set; }

				[JsonProperty("count_per_page")]
				public int countPerPage { get; set; }
			}

			[JsonProperty("group_data")]
			public List<GroupInfo> groupData;

			[JsonProperty("l_checked")]
			public int loginBonusChecked;

			[JsonProperty("beginner_checked")]
			public int beginnerBonusChecked;

			[JsonProperty("active")]
			public int active;

			[JsonProperty("second")]
			public int second;

			[JsonProperty("vip1")]
			public int vip1Duetime;

			[JsonProperty("vip2")]
			public int vip2Duetime;

			[JsonProperty("vip3")]
			public int vip3Duetime;
		}

		private readonly float _SYNC_CHECK_TIME_PERIOD = 10f;

		private float _SYNC_CHECK_REAL_TIME;

		public EventDispatcher<LoginBonusEvent> Event { get; private set; }

		public bool AllLoginBonusGroupChecked
		{
			get
			{
				foreach (LoginBonusData value in GroupData.Values)
				{
					if (!value.Checked)
					{
						return false;
					}
				}
				return true;
			}
		}

		public bool BeginnerRewardChecked { get; private set; }

		public Dictionary<int, LoginBonusData> GroupData { get; private set; }

		public bool Active { get; private set; }

		public int SecondToNextReset { get; private set; }

		public int Vip1Duetime { get; private set; }

		public int Vip2Duetime { get; private set; }

		public int Vip3Duetime { get; private set; }

		private void Awake()
		{
			Event = new EventDispatcher<LoginBonusEvent>();
		}

		private void OnDestroy()
		{
			Timing.KillCoroutines(GetInstanceID());
		}

		public uint GetUnixTimestamp()
		{
			return (uint)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
		}

		public bool Vip1Enable()
		{
			return (GetUnixTimestamp() <= Vip1Duetime) ? true : false;
		}

		public bool Vip2Enable()
		{
			return (GetUnixTimestamp() <= Vip2Duetime) ? true : false;
		}

		public bool Vip3Enable()
		{
			return (GetUnixTimestamp() <= Vip3Duetime) ? true : false;
		}

		public int GetGroupDayCount(int group)
		{
			if (!GroupData.ContainsKey(group))
			{
				Log.Warn("Invalid login bonus group {0} to get day count", group);
				return 0;
			}
			return GroupData[group].DayCount;
		}

		public DateTime GetGroupDurationStartDate(int group)
		{
			if (!GroupData.ContainsKey(group))
			{
				Log.Warn("Invalid login bonus group {0} to get duration start date", group);
				return EpochTime.ToDateTime(0.0).ToLocalTime();
			}
			return GroupData[group].Start.ToLocalTime();
		}

		public DateTime GetGroupDurationEndDate(int group)
		{
			if (!GroupData.ContainsKey(group))
			{
				Log.Warn("Invalid login bonus group {0} to get duration end date", group);
				return EpochTime.ToDateTime(0.0).ToLocalTime();
			}
			return GroupData[group].End.ToLocalTime();
		}

		public int GetMaxCountPerPage(int group)
		{
			if (!GroupData.ContainsKey(group))
			{
				Log.Warn("Invalid login bonus group {0} to get day count", group);
				return 0;
			}
			return GroupData[group].CountPerPage;
		}

		public LoginBonusRpcReq SendSyncReq(float timeout = 0f)
		{
			LoginBonusRpcReq loginBonusRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<LoginBonusRpcReq>(timeout, new object[0]);
			if (loginBonusRpcReq.Error == null)
			{
				loginBonusRpcReq.Execute(LoginBonusRpcCmd.SyncReq, null);
			}
			return loginBonusRpcReq;
		}

		public LoginBonusRpcReq SendLoginBonusCheckedReq(int group, float timeout = 0f)
		{
			if (!GroupData.ContainsKey(group) || GroupData[group].Checked)
			{
				LoginBonusRpcReq loginBonusRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<LoginBonusRpcReq>(timeout, new object[0]);
				loginBonusRpcReq.Done(null);
				return loginBonusRpcReq;
			}
			LoginBonusRpcReq loginBonusRpcReq2 = BR.GAsyncOpMgr.CreateManagedAsyncOp<LoginBonusRpcReq>(timeout, new object[0]);
			List<uint> list = new List<uint>();
			list.Add((uint)group);
			List<uint> list2 = list;
			if (loginBonusRpcReq2.Error == null)
			{
				loginBonusRpcReq2.Execute(LoginBonusRpcCmd.LoginBonusCheckedReq, list2);
			}
			return loginBonusRpcReq2;
		}

		public LoginBonusRpcReq SendBeginnerBonusCheckedReq(float timeout = 0f)
		{
			LoginBonusRpcReq loginBonusRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<LoginBonusRpcReq>(timeout, new object[0]);
			if (loginBonusRpcReq.Error == null)
			{
				loginBonusRpcReq.Execute(LoginBonusRpcCmd.BeginnerBonusCheckedReq, null);
			}
			return loginBonusRpcReq;
		}

		public LoginBonusRpcReq SendCheckReq(float timeout = 0f)
		{
			LoginBonusRpcReq loginBonusRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<LoginBonusRpcReq>(timeout, new object[0]);
			if (loginBonusRpcReq.Error == null)
			{
				loginBonusRpcReq.Execute(LoginBonusRpcCmd.SyncReq, null);
			}
			return loginBonusRpcReq;
		}

		public void OnClientCmdReceived(LoginBonusRpcCmd cmd, ulong id, List<uint> intArgs, List<string> strArgs)
		{
			LoginBonusRpcErrno loginBonusRpcErrno = (LoginBonusRpcErrno)intArgs[0];
			if (loginBonusRpcErrno == LoginBonusRpcErrno.Success)
			{
				switch (cmd)
				{
				case LoginBonusRpcCmd.SyncRply:
					HandleSyncCmd(intArgs, strArgs);
					break;
				case LoginBonusRpcCmd.LoginBonusCheckedRply:
					HandleLoginBonusCheckedCmd(intArgs, strArgs);
					break;
				case LoginBonusRpcCmd.BeginnerBonusCheckedRply:
					HandleBeginnerBonusCheckedCmd(intArgs, strArgs);
					break;
				default:
					Log.Warn("Unknown RPC cmd '{0}' received", cmd);
					break;
				}
			}
			if (BR.GAsyncOpMgr.HasManagedAsyncOp(id))
			{
				LoginBonusRpcReq managedAsyncOp = BR.GAsyncOpMgr.GetManagedAsyncOp<LoginBonusRpcReq>(id);
				managedAsyncOp.Done(LoginBonusRpcReq.ToLoginBonusException(loginBonusRpcErrno));
			}
		}

		private void HandleSyncCmd(List<uint> intArgs, List<string> strArgs)
		{
			string json = strArgs[0];
			LoginBonusSyncData obj = null;
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				Log.Error("Login bonus sync data deserializing error");
				return;
			}
			Active = obj.active == 1;
			BeginnerRewardChecked = obj.beginnerBonusChecked == 1;
			SecondToNextReset = obj.second;
			Vip1Duetime = obj.vip1Duetime;
			Vip2Duetime = obj.vip2Duetime;
			Vip3Duetime = obj.vip3Duetime;
			GroupData = new Dictionary<int, LoginBonusData>();
			for (int i = 0; i < obj.groupData.Count; i++)
			{
				GroupData.Add(obj.groupData[i].group, new LoginBonusData
				{
					DayCount = obj.groupData[i].day,
					RewardDay = obj.groupData[i].rDay,
					Start = EpochTime.ToDateTime(obj.groupData[i].start).ToLocalTime(),
					End = EpochTime.ToDateTime(obj.groupData[i].end).ToLocalTime(),
					Checked = (obj.groupData[i].check == 1),
					CountPerPage = obj.groupData[i].countPerPage
				});
			}
			Timing.KillCoroutines(GetInstanceID());
			int num = UnityEngine.Random.Range(5, 15);
			_SYNC_CHECK_REAL_TIME = Time.realtimeSinceStartup + (float)SecondToNextReset + (float)num;
			Timing.RunCoroutine(CheckTimeToSync(), GetInstanceID());
			Event.Dispatch(1, new LoginBonusEvent());
			if (Active)
			{
				Event.Dispatch(4, new LoginBonusEvent());
			}
		}

		private void HandleLoginBonusCheckedCmd(List<uint> intArgs, List<string> strArgs)
		{
			int key = (int)intArgs[1];
			if (GroupData.ContainsKey(key))
			{
				GroupData[key].Checked = true;
			}
			Event.Dispatch(2, new LoginBonusEvent());
		}

		private void HandleBeginnerBonusCheckedCmd(List<uint> intArgs, List<string> strArgs)
		{
			BeginnerRewardChecked = true;
			Event.Dispatch(5, new LoginBonusEvent());
		}

		private IEnumerator<float> CheckTimeToSync()
		{
			while (Time.realtimeSinceStartup <= _SYNC_CHECK_REAL_TIME)
			{
				yield return Timing.WaitForSeconds(_SYNC_CHECK_TIME_PERIOD);
			}
			SendSyncReq(0f);
		}
	}
}
