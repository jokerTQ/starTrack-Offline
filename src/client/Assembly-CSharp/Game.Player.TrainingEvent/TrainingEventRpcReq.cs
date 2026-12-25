using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;
using TitanStack;

namespace Game.Player.TrainingEvent
{
	public class TrainingEventRpcReq : AsyncOpBase
	{
		private TrainingEventException _trainingEventException;

		public TrainingEventException TrainingEventException
		{
			get
			{
				if (_trainingEventException == null && base.InternalError != null)
				{
					int no = base.InternalError.No;
					if (no == 5)
					{
						_trainingEventException = new TrainingEventException(16);
					}
					else
					{
						_trainingEventException = new TrainingEventException(17, base.InternalError.ToString());
					}
				}
				return _trainingEventException;
			}
		}

		public override ExceptionBase Error => TrainingEventException;

		public TrainingEventRpcReq(ulong id, float timeout)
			: base(id, timeout)
		{
			_trainingEventException = null;
		}

		protected override void OnExecute(params object[] args)
		{
			TrainingEventRpcRequestCmd cmd = (TrainingEventRpcRequestCmd)(int)args[0];
			List<uint> intArgs = (List<uint>)args[1];
			SendTrainingEventServerCmd(cmd, base.Id, intArgs);
		}

		public void Done(TrainingEventException trainingEventException)
		{
			_trainingEventException = trainingEventException;
			Done();
		}

		public static TrainingEventException ToTrainingEventException(TrainingEventRpcErrno errno, params object[] args)
		{
			switch (errno)
			{
			case TrainingEventRpcErrno.Success:
				return null;
			case TrainingEventRpcErrno.SyncError:
				return new TrainingEventException(34);
			case TrainingEventRpcErrno.ExecuteError:
				return new TrainingEventException(35);
			case TrainingEventRpcErrno.PurchaseError:
				return new TrainingEventException(36);
			case TrainingEventRpcErrno.RushError:
				return new TrainingEventException(37);
			case TrainingEventRpcErrno.CooldownNotOver:
				return new TrainingEventException(32);
			default:
				return new TrainingEventException(33, errno);
			}
		}

		protected static void SendTrainingEventServerCmd(TrainingEventRpcRequestCmd cmd, ulong id, List<uint> intArgs)
		{
			ServerRpc.PlayerTrainingEventServerCmd((uint)cmd, id, intArgs);
		}
	}
}
