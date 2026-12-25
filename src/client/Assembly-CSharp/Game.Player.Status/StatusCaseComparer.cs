using System.Collections.Generic;

namespace Game.Player.Status
{
	public class StatusCaseComparer : IEqualityComparer<StatusCase>
	{
		private static StatusCaseComparer _inst;

		public static StatusCaseComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new StatusCaseComparer();
				}
				return _inst;
			}
		}

		public bool Equals(StatusCase x, StatusCase y)
		{
			return x == y;
		}

		public int GetHashCode(StatusCase x)
		{
			return (int)x;
		}
	}
}
