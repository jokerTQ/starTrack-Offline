using Game.Core.Event;

namespace Game.Gui.Component.Battle.Disc
{
	public class BattleDiscEvent : EventBase
	{
		public static readonly int ATTACK_BUTTON = 1;

		public static readonly int CRAFT_BUTTON = 2;

		public static readonly int ITEM_BUTTON = 3;

		public static readonly int FLEE_BUTTON = 4;

		public static readonly int MOVE_BUTTON = 5;

		public static readonly int ART_BUTTON = 6;

		public static readonly int STANDBY_BUTTON = 7;

		public static readonly int WATCH_BUTTON = 8;

		public static readonly int CHANGE_BUTTON = 9;

		public static readonly int SBREAK_BUTTON = 10;

		public object EventArg { get; private set; }

		public BattleDiscEvent(object e = null)
		{
			EventArg = e;
		}
	}
}
