using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;
using TitanStack;

namespace Game.Player.LimitedReward
{
	public class LimitedRewardRpcReq : AsyncOpBase
	{
		private LimitedRewardException _limitedRewardException;

		public LimitedRewardException LimitedRewardException
		{
			get
			{
				if (_limitedRewardException == null && base.InternalError != null)
				{
					int no = base.InternalError.No;
					if (no == 5)
					{
						_limitedRewardException = new LimitedRewardException(16);
					}
					else
					{
						_limitedRewardException = new LimitedRewardException(17, base.InternalError.ToString());
					}
				}
				return _limitedRewardException;
			}
		}

		public override ExceptionBase Error => LimitedRewardException;

		public LimitedRewardRpcReq(ulong id, float timeout)
			: base(id, timeout)
		{
			_limitedRewardException = null;
		}

		protected override void OnExecute(params object[] args)
		{
			LimitedRewardRpcRequestCmd cmd = (LimitedRewardRpcRequestCmd)(int)args[0];
			List<uint> intArgs = (List<uint>)args[1];
			SendLimitedRewardServerCmd(cmd, base.Id, intArgs);
		}

		public void Done(LimitedRewardException limitedRewardException)
		{
			_limitedRewardException = limitedRewardException;
			Done();
		}

		public static LimitedRewardException ToLimitedRewardException(LimitedRewardRpcErrno errno, params object[] args)
		{
			switch (errno)
			{
			case LimitedRewardRpcErrno.Success:
				return null;
			case LimitedRewardRpcErrno.SyncError:
				return new LimitedRewardException(34);
			case LimitedRewardRpcErrno.ReceiveError:
				return new LimitedRewardException(35);
			case LimitedRewardRpcErrno.CooldownNotOver:
				return new LimitedRewardException(32);
			default:
				return new LimitedRewardException(33, errno);
			}
		}

		protected static void SendLimitedRewardServerCmd(LimitedRewardRpcRequestCmd cmd, ulong id, List<uint> intArgs)
		{
			ServerRpc.PlayerLimitedRewardServerCmd((uint)cmd, id, intArgs);
		}
	}
}
