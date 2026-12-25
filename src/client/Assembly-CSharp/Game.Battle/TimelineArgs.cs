using System.Collections.Generic;
using Game.Battle.Role;

namespace Game.Battle
{
	public class TimelineArgs
	{
		public bool HasTarry { get; set; }

		public float CurrentTarry { get; set; }

		public int AffectedDelay { get; set; }

		public List<BattleUnit> AffectedUnits { get; set; }

		public List<BattleUnit> ResurrectUnits { get; set; }

		public TimelineArgs()
		{
			HasTarry = false;
			AffectedUnits = new List<BattleUnit>();
			ResurrectUnits = new List<BattleUnit>();
		}
	}
}
