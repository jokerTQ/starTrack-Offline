using System.Collections.Generic;

namespace Game.Player.Role
{
	public static class TeamDefine
	{
		public const int STARTERS_NUMBER = 4;

		public const int SUBSTITUTES_NUMBER = 4;

		public const int DEFAULT_SLOT_COUNT = 3;

		public const int MAX_SLOT_COUNT = 8;

		public const int ERROR_INDEX = 99;

		public static readonly List<int> SLOT_TRIGGER_IDS = new List<int> { 12038, 12039, 12040, 12041, 12042 };
	}
}
