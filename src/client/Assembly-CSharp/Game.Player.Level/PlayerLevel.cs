using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Player.Common;
using Game.Player.Trigger;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;

namespace Game.Player.Level
{
	public sealed class PlayerLevel : PlayerBase<PlayerLevel>
	{
		[JsonObject(MemberSerialization.OptIn)]
		private sealed class LevelSyncData
		{
			[JsonProperty("levels")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<string, Level> levels;
		}

		private Dictionary<string, Level> _levels;

		private DataSegment<LevelSyncData> _syncDataSegment;

		public EventDispatcher<LevelEvent> Event { get; private set; }

		public bool HasUniqueLevel(LevelType type)
		{
			LevelSetting levelSetting = LevelDefine.GetLevelSetting(type);
			return levelSetting.unique && HasLevel(levelSetting.uid);
		}

		public bool HasLevel(string uid)
		{
			return _levels.ContainsKey(uid);
		}

		public Level GetUniqueLevel(LevelType type)
		{
			if (!HasUniqueLevel(type))
			{
				throw new LevelException(1, type);
			}
			LevelSetting levelSetting = LevelDefine.GetLevelSetting(type);
			return GetLevel(levelSetting.uid);
		}

		public Level GetLevel(string uid)
		{
			if (!HasLevel(uid))
			{
				throw new LevelException(2, uid);
			}
			return _levels[uid];
		}

		public void OnClientCmdReceived(LevelRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case LevelRpcClientCmd.Sync:
				HandleSyncCmd(intargs, strargs);
				break;
			case LevelRpcClientCmd.Update:
				HandleUpdateCmd(intargs, strargs);
				break;
			case LevelRpcClientCmd.Create:
				HandleCreateCmd(intargs, strargs);
				break;
			case LevelRpcClientCmd.Remove:
				HandleRemoveCmd(intargs, strargs);
				break;
			case LevelRpcClientCmd.Error:
				HandleErrorCmd(intargs, strargs);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		public void SendSyncCmd()
		{
			ServerRpc.PlayerLevelServerCmd(256u);
		}

		public AsyncOpBase SendSyncCmd(float timeout)
		{
			SendSyncCmd();
			return WaitRpcEvents(timeout, 1);
		}

		private void HandleSyncCmd(List<uint> intargs, List<string> strargs)
		{
			string segment = strargs[0];
			if (_syncDataSegment == null)
			{
				_syncDataSegment = new DataSegment<LevelSyncData>();
			}
			_syncDataSegment.Recover(segment);
			if (_syncDataSegment.IsRecovered)
			{
				_levels = _syncDataSegment.Data.levels;
				_syncDataSegment = null;
				Event.Dispatch(1, new LevelEvent());
			}
		}

		private void HandleUpdateCmd(List<uint> intargs, List<string> strargs)
		{
			string json = strargs[0];
			Level obj = null;
			if (JsonSerializationUtil.DeserializeObject(json, ref obj) && HasLevel(obj.Uid))
			{
				Level level = GetLevel(obj.Uid);
				SetLevel(obj);
				int roleLevelUpTime = (int)intargs[0];
				LevelUpdatedEventArgs levelUpdatedEventArgs = new LevelUpdatedEventArgs();
				levelUpdatedEventArgs.OldLevel = level;
				levelUpdatedEventArgs.NewLevel = obj;
				levelUpdatedEventArgs.RoleLevelUpTime = roleLevelUpTime;
				LevelUpdatedEventArgs eventArgs = levelUpdatedEventArgs;
				Event.Dispatch(2, new LevelEvent(eventArgs));
				if (level.Lv != obj.Lv)
				{
					SingletonBase<PlayerTrigger>.Instance.OnConditionChanged(4098);
				}
				if (level.Xp != obj.Xp)
				{
					SingletonBase<PlayerTrigger>.Instance.OnConditionChanged(4099);
				}
			}
		}

		private void HandleCreateCmd(List<uint> intargs, List<string> strargs)
		{
			string json = strargs[0];
			Level obj = null;
			if (JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				SetLevel(obj);
			}
		}

		private void HandleRemoveCmd(List<uint> intargs, List<string> strargs)
		{
			string uid = strargs[0];
			DelLevel(uid);
		}

		private void HandleErrorCmd(List<uint> intargs, List<string> strargs)
		{
			LevelRpcErrno errno = (LevelRpcErrno)intargs[0];
			LevelRpcErrorEventArgs levelRpcErrorEventArgs = new LevelRpcErrorEventArgs();
			levelRpcErrorEventArgs.Errno = errno;
			LevelRpcErrorEventArgs eventArgs = levelRpcErrorEventArgs;
			Event.Dispatch(3, new LevelEvent(eventArgs));
		}

		private EventWaiter<LevelEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<LevelEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<LevelEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerLevel>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(3);
			eventWaiter.OnInterrupted = delegate(LevelEvent evt)
			{
				LevelRpcErrorEventArgs levelRpcErrorEventArgs = (LevelRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(levelRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private LevelException RpcErrorToException(LevelRpcErrno errno)
		{
			if (errno == LevelRpcErrno.CooldownNotOver)
			{
				return new LevelException(16);
			}
			return new LevelException(17, errno);
		}

		private void Awake()
		{
			_levels = new Dictionary<string, Level>();
			Event = new EventDispatcher<LevelEvent>();
		}

		private void SetLevel(Level level)
		{
			_levels[level.Uid] = level;
		}

		private void DelLevel(string uid)
		{
			_levels.Remove(uid);
		}
	}
}
