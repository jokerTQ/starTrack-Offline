using System.Collections.Generic;

namespace Game.Player.Role
{
	public class SkillInfoEffect
	{
		public Dictionary<int, uint> EpCostRate { get; set; }

		public float CpCostRate { get; set; }

		public float CpCostPoint { get; set; }

		public Dictionary<int, int> TarryRate { get; set; }

		public Dictionary<int, int> SpellingTarry { get; set; }

		public int ItemRange { get; set; }
	}
}
