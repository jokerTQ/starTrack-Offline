using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;
using TitanStack;

namespace Game.Player.Conquering
{
	public class ConqueringRpcReq : AsyncOpBase
	{
		private ConqueringException _conqueringException;

		public ConqueringException ConqueringException
		{
			get
			{
				if (_conqueringException == null && base.InternalError != null)
				{
					int no = base.InternalError.No;
					if (no == 5)
					{
						_conqueringException = new ConqueringException(16);
					}
					else
					{
						_conqueringException = new ConqueringException(17, base.InternalError.ToString());
					}
				}
				return _conqueringException;
			}
		}

		public override ExceptionBase Error => ConqueringException;

		public ConqueringRpcReq(ulong id, float timeout)
			: base(id, timeout)
		{
			_conqueringException = null;
		}

		protected override void OnExecute(params object[] args)
		{
			ConqueringRpcRequestCmd cmd = (ConqueringRpcRequestCmd)(int)args[0];
			List<uint> intArgs = (List<uint>)args[1];
			List<string> strArgs = (List<string>)args[2];
			SendConqueringServerCmd(cmd, base.Id, intArgs, strArgs);
		}

		public void Done(ConqueringException conqueringException)
		{
			_conqueringException = conqueringException;
			Done();
		}

		public static ConqueringException ToConqueringException(ConqueringRpcErrno errno, params object[] args)
		{
			switch (errno)
			{
			case ConqueringRpcErrno.Success:
				return null;
			case ConqueringRpcErrno.SyncError:
				return new ConqueringException(34);
			case ConqueringRpcErrno.NewRoundError:
				return new ConqueringException(35);
			case ConqueringRpcErrno.BattleStartError:
				return new ConqueringException(36);
			case ConqueringRpcErrno.BattleEndError:
				return new ConqueringException(37);
			case ConqueringRpcErrno.RewardError:
				return new ConqueringException(38);
			case ConqueringRpcErrno.RestartError:
				return new ConqueringException(39);
			case ConqueringRpcErrno.TeamEditError:
				return new ConqueringException(40);
			case ConqueringRpcErrno.CooldownNotOver:
				return new ConqueringException(32);
			default:
				return new ConqueringException(33, errno);
			}
		}

		protected static void SendConqueringServerCmd(ConqueringRpcRequestCmd cmd, ulong id, List<uint> intArgs, List<string> strArgs)
		{
			ServerRpc.PlayerConqueringServerCmd((uint)cmd, id, intArgs, strArgs);
		}
	}
}
