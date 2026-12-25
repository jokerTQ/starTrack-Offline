using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;
using TitanStack;

namespace Game.Player.EventDungeon
{
	public class EventDungeonRpcReq : AsyncOpBase
	{
		private EventDungeonException _EventDungeonException;

		public EventDungeonException EventDungeonException
		{
			get
			{
				if (_EventDungeonException == null && base.InternalError != null)
				{
					int no = base.InternalError.No;
					if (no == 5)
					{
						_EventDungeonException = new EventDungeonException(16);
					}
					else
					{
						_EventDungeonException = new EventDungeonException(17, base.InternalError.ToString());
					}
				}
				return _EventDungeonException;
			}
		}

		public override ExceptionBase Error => EventDungeonException;

		public EventDungeonRpcReq(ulong id, float timeout)
			: base(id, timeout)
		{
			_EventDungeonException = null;
		}

		protected override void OnExecute(params object[] args)
		{
			EventDungeonRpcCmd cmd = (EventDungeonRpcCmd)(int)args[0];
			List<uint> intArgs = args[1] as List<uint>;
			List<string> strArgs = args[2] as List<string>;
			SendEventDungeonServerCmd(cmd, base.Id, intArgs, strArgs);
		}

		public void Done(EventDungeonException eventDungeonException)
		{
			_EventDungeonException = eventDungeonException;
			Done();
		}

		public static EventDungeonException ToEventDungeonException(EventDungeonRpcErrno errno, params object[] args)
		{
			switch (errno)
			{
			case EventDungeonRpcErrno.Success:
			case EventDungeonRpcErrno.EventAlreadyCreate:
			case EventDungeonRpcErrno.EventNotExist:
			case EventDungeonRpcErrno.AlreadyJoin:
			case EventDungeonRpcErrno.CanNotWithDraw:
			case EventDungeonRpcErrno.WithDrawFail:
			case EventDungeonRpcErrno.EnergyEnough:
			case EventDungeonRpcErrno.AlreadyClose:
				return null;
			case EventDungeonRpcErrno.CooldownNotOver:
				return new EventDungeonException(32);
			default:
				return new EventDungeonException(33, errno);
			}
		}

		protected static void SendEventDungeonServerCmd(EventDungeonRpcCmd cmd, ulong id, List<uint> intArgs, List<string> strArgs)
		{
			ServerRpc.PlayerEventDungeonServerCmd((uint)cmd, id, intArgs, strArgs);
		}
	}
}
