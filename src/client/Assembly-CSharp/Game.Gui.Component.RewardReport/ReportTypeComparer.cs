using System.Collections.Generic;

namespace Game.Gui.Component.RewardReport
{
	public class ReportTypeComparer : IEqualityComparer<ReportType>
	{
		private static ReportTypeComparer _inst;

		internal static ReportTypeComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new ReportTypeComparer();
				}
				return _inst;
			}
		}

		public bool Equals(ReportType x, ReportType y)
		{
			return x == y;
		}

		public int GetHashCode(ReportType x)
		{
			return (int)x;
		}
	}
}
