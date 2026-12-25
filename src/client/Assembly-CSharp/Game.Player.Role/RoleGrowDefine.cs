using System.Collections.Generic;

namespace Game.Player.Role
{
	public static class RoleGrowDefine
	{
		public const float HP_COEFFICIENT = 25f;

		public static readonly Dictionary<int, float> RARITY_GROW = new Dictionary<int, float>(12)
		{
			{ 0, 0f },
			{ 1, 1f },
			{ 2, 1f },
			{ 3, 1f },
			{ 4, 1f },
			{ 5, 1f },
			{ 6, 1f },
			{ 7, 1f },
			{ 8, 1f },
			{ 9, 1f },
			{ 10, 1f },
			{ 11, 1f }
		};
	}
}
