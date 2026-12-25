using System;
using Game.Player.Role;

namespace Game.Role.Formula
{
	public class KizunaFormula1 : KizunaFormulaBase
	{
		public override double GetAddition(RoleData role)
		{
			int level = role.level;
			int rarity = role.Rarity;
			double num = 0.0;
			return Math.Round((1.0 + (double)(rarity * 100 + level * 2) / 1000.0) / 8.0, 2);
		}
	}
}
