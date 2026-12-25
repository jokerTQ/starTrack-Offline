using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Player.Trigger;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;

namespace Game.Player.Energy
{
	public sealed class PlayerEnergy : PlayerBase<PlayerEnergy>
	{
		[JsonObject(MemberSerialization.OptIn)]
		private sealed class EnergySyncData
		{
			[JsonProperty("energies")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, Energy> energies;
		}

		private Dictionary<int, Energy> _energies;

		public EventDispatcher<EnergyEvent> Event { get; private set; }

		public int GetEnergy(EnergyType type)
		{
			return GetEnergy((int)type);
		}

		public int GetEnergy(int energyId)
		{
			if (!_energies.ContainsKey(energyId))
			{
				return 0;
			}
			return _energies[energyId].GetEnergy();
		}

		public int GetEnergyCap(EnergyType type)
		{
			return GetEnergyCap((int)type);
		}

		public int GetEnergyCap(int energyId)
		{
			if (!_energies.ContainsKey(energyId))
			{
				return 0;
			}
			return _energies[energyId].GetEnergyCap();
		}

		public int GetCountdown(EnergyType type)
		{
			return GetCountdown((int)type);
		}

		public int GetCountdown(int energyId)
		{
			if (!_energies.ContainsKey(energyId))
			{
				return -1;
			}
			return _energies[energyId].GetCountdown();
		}

		public void OnClientCmdReceived(EnergyRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case EnergyRpcClientCmd.Sync:
				HandleSyncCmd(intargs, strargs);
				break;
			case EnergyRpcClientCmd.Update:
				HandleUpdateCmd(intargs, strargs);
				break;
			case EnergyRpcClientCmd.Error:
				HandleErrorCmd(intargs, strargs);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		public void SendSyncCmd()
		{
			ServerRpc.PlayerEnergyServerCmd(256u);
		}

		public AsyncOpBase SendSyncCmd(float timeout)
		{
			SendSyncCmd();
			return WaitRpcEvents(timeout, 1);
		}

		private void HandleSyncCmd(List<uint> intargs, List<string> strargs)
		{
			string json = strargs[0];
			EnergySyncData obj = null;
			if (JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				_energies = obj.energies;
				SendApFillUpNotifi();
				Event.Dispatch(1, new EnergyEvent());
			}
		}

		private void HandleUpdateCmd(List<uint> intargs, List<string> strargs)
		{
			string json = strargs[0];
			Energy obj = null;
			if (!JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				return;
			}
			int type = obj.Type;
			if (_energies.ContainsKey(type))
			{
				Energy energy = _energies[type];
				_energies[type] = obj;
				EnergyUpdatedEventArgs energyUpdatedEventArgs = new EnergyUpdatedEventArgs();
				energyUpdatedEventArgs.OldEnergy = energy;
				energyUpdatedEventArgs.NewEnergy = obj;
				EnergyUpdatedEventArgs eventArgs = energyUpdatedEventArgs;
				Event.Dispatch(2, new EnergyEvent(eventArgs));
				SendApFillUpNotifi();
				if (energy.GetEnergy() != obj.GetEnergy())
				{
					SingletonBase<PlayerTrigger>.Instance.OnConditionChanged(4097);
				}
			}
		}

		private void HandleErrorCmd(List<uint> intargs, List<string> strargs)
		{
			EnergyRpcErrno errno = (EnergyRpcErrno)intargs[0];
			EnergyRpcErrorEventArgs energyRpcErrorEventArgs = new EnergyRpcErrorEventArgs();
			energyRpcErrorEventArgs.Errno = errno;
			EnergyRpcErrorEventArgs eventArgs = energyRpcErrorEventArgs;
			Event.Dispatch(3, new EnergyEvent(eventArgs));
		}

		private EventWaiter<EnergyEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<EnergyEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<EnergyEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerEnergy>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(3);
			eventWaiter.OnInterrupted = delegate(EnergyEvent evt)
			{
				EnergyRpcErrorEventArgs energyRpcErrorEventArgs = (EnergyRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(energyRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private EnergyException RpcErrorToException(EnergyRpcErrno errno)
		{
			if (errno == EnergyRpcErrno.CooldownNotOver)
			{
				return new EnergyException(32);
			}
			return new EnergyException(33, errno);
		}

		private void SendApFillUpNotifi()
		{
			int energy = GetEnergy(EnergyType.Action);
			int energyCap = GetEnergyCap(EnergyType.Action);
			int countdown = SingletonBase<PlayerEnergy>.Instance.GetCountdown(EnergyType.Action);
			int energyAutofillFirstParam = EnergyDefine.GetEnergyAutofillFirstParam(EnergyType.Action);
			int num = (energyCap - energy - 1) * energyAutofillFirstParam + countdown;
			if (num < 0)
			{
				num = 0;
			}
			BR.GNoti.SendEnergyFillUp(num);
		}

		private void Awake()
		{
			_energies = new Dictionary<int, Energy>();
			Event = new EventDispatcher<EnergyEvent>();
		}

		private void OnDestroy()
		{
			_energies = null;
			Event.Dispose();
			Event = null;
		}
	}
}
