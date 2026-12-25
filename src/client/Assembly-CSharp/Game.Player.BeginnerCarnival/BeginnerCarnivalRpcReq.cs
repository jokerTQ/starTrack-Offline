using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;
using TitanStack;

namespace Game.Player.BeginnerCarnival
{
	public class BeginnerCarnivalRpcReq : AsyncOpBase
	{
		private BeginnerCarnivalException _bginnerCarnivalException;

		public BeginnerCarnivalException BeginnerCarnivalException
		{
			get
			{
				if (_bginnerCarnivalException == null && base.InternalError != null)
				{
					int no = base.InternalError.No;
					if (no == 5)
					{
						_bginnerCarnivalException = new BeginnerCarnivalException(16);
					}
					else
					{
						_bginnerCarnivalException = new BeginnerCarnivalException(17, base.InternalError.ToString());
					}
				}
				return _bginnerCarnivalException;
			}
		}

		public override ExceptionBase Error => BeginnerCarnivalException;

		public BeginnerCarnivalRpcReq(ulong id, float timeout)
			: base(id, timeout)
		{
			_bginnerCarnivalException = null;
		}

		protected override void OnExecute(params object[] args)
		{
			BeginnerCarnivalRpcRequestCmd cmd = (BeginnerCarnivalRpcRequestCmd)(int)args[0];
			List<uint> intArgs = (List<uint>)args[1];
			SendBeginnerCarnivalServerCmd(cmd, base.Id, intArgs);
		}

		public void Done(BeginnerCarnivalException bginnerCarnivalException)
		{
			_bginnerCarnivalException = bginnerCarnivalException;
			Done();
		}

		public static BeginnerCarnivalException ToBeginnerCarnivalException(BeginnerCarnivalRpcErrno errno, params object[] args)
		{
			switch (errno)
			{
			case BeginnerCarnivalRpcErrno.Success:
				return null;
			case BeginnerCarnivalRpcErrno.SyncError:
				return new BeginnerCarnivalException(34);
			case BeginnerCarnivalRpcErrno.ReceiveError:
				return new BeginnerCarnivalException(35);
			case BeginnerCarnivalRpcErrno.StartError:
				return new BeginnerCarnivalException(36);
			case BeginnerCarnivalRpcErrno.CooldownNotOver:
				return new BeginnerCarnivalException(32);
			default:
				return new BeginnerCarnivalException(33, errno);
			}
		}

		protected static void SendBeginnerCarnivalServerCmd(BeginnerCarnivalRpcRequestCmd cmd, ulong id, List<uint> intArgs)
		{
			ServerRpc.PlayerBeginnerCarnivalServerCmd((uint)cmd, id, intArgs);
		}
	}
}
