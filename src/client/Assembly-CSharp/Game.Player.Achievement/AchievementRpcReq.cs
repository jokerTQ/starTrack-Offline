using System;
using Game.Core.Async;
using Game.Core.Common;
using TitanStack;

namespace Game.Player.Achievement
{
	public class AchievementRpcReq : AsyncOpBase
	{
		private AchievementException _achievementException;

		public AchievementException AchievementException
		{
			get
			{
				if (_achievementException == null && base.InternalError != null)
				{
					int no = base.InternalError.No;
					if (no == 5)
					{
						_achievementException = new AchievementException(16);
					}
					else
					{
						_achievementException = new AchievementException(17, base.InternalError.ToString());
					}
				}
				return _achievementException;
			}
		}

		public override ExceptionBase Error => AchievementException;

		public AchievementRpcReq(ulong id, float timeout)
			: base(id, timeout)
		{
			_achievementException = null;
		}

		protected override void OnExecute(params object[] args)
		{
			AchievementRpcRequestCmd cmd = (AchievementRpcRequestCmd)(int)args[0];
			uint intArg = Convert.ToUInt32(args[1]);
			SendAchievementServerCmd(cmd, base.Id, intArg);
		}

		public void Done(AchievementException achievementException)
		{
			_achievementException = achievementException;
			Done();
		}

		public static AchievementException ToAchievementException(AchievementRpcErrno errno, params object[] args)
		{
			switch (errno)
			{
			case AchievementRpcErrno.Success:
				return null;
			case AchievementRpcErrno.InitError:
				return new AchievementException(34);
			case AchievementRpcErrno.PollError:
				return new AchievementException(35);
			case AchievementRpcErrno.RewardError:
				return new AchievementException(36);
			case AchievementRpcErrno.RewardAllError:
				return new AchievementException(37);
			case AchievementRpcErrno.RoleExchangeError:
				return new AchievementException(38);
			case AchievementRpcErrno.SharingError:
				return new AchievementException(38);
			case AchievementRpcErrno.CooldownNotOver:
				return new AchievementException(32, args[0]);
			default:
				return new AchievementException(33, args[0]);
			}
		}

		protected static void SendAchievementServerCmd(AchievementRpcRequestCmd cmd, ulong id, uint intArg)
		{
			ServerRpc.PlayerAchievementServerCmd((uint)cmd, id, intArg);
		}
	}
}
