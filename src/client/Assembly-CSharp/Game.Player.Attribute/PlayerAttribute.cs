using Game.Core.Player;

namespace Game.Player.Attribute
{
	public sealed class PlayerAttribute : PlayerBase<PlayerAttribute>
	{
		public int Lv { get; private set; }

		public int Hp { get; private set; }

		public int Ep { get; private set; }

		public int Str { get; private set; }

		public int Def { get; private set; }

		public int Ats { get; private set; }

		public int Adf { get; private set; }

		public int Spd { get; private set; }

		public int Dex { get; private set; }

		public int Agl { get; private set; }

		public int Rng { get; private set; }

		public int Hit { get; private set; }

		public int Miss { get; private set; }

		public int Critical { get; private set; }

		public int Earth { get; private set; }

		public int Water { get; private set; }

		public int Fire { get; private set; }

		public int Wind { get; private set; }

		public int Time { get; private set; }

		public int Space { get; private set; }

		public int Illusion { get; private set; }

		public int DmgReduce { get; private set; }

		private void Awake()
		{
			Lv = 0;
			Hp = 0;
			Ep = 0;
			Str = 0;
			Def = 0;
			Ats = 0;
			Adf = 0;
			Spd = 0;
			Dex = 0;
			Agl = 0;
			Rng = 0;
			Hit = 0;
			Miss = 0;
			Critical = 0;
			Earth = 0;
			Water = 0;
			Fire = 0;
			Wind = 0;
			Time = 0;
			Space = 0;
			Illusion = 0;
			DmgReduce = 0;
		}
	}
}
