using System.Collections.Generic;

namespace Game.Player.TrainingEvent
{
	public class TrainingEventRpcRequestCmdComparer : IEqualityComparer<TrainingEventRpcRequestCmd>
	{
		public bool Equals(TrainingEventRpcRequestCmd x, TrainingEventRpcRequestCmd y)
		{
			return x == y;
		}

		public int GetHashCode(TrainingEventRpcRequestCmd x)
		{
			return (int)x;
		}
	}
}
