using System.Collections.Generic;
using Game.Player.Currency;

namespace Game.Player.Role
{
	public class RoleTrainingResult
	{
		public Dictionary<CurrencyType, int> currencies;

		public int lv;

		public int xp;

		public int luck;

		public int increasedXp;

		public int redundantXp;

		public bool upgradePhysical;

		public bool upgradeMagic;
	}
}
