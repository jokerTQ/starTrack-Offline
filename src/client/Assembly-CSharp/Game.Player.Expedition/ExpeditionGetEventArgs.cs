using System.Collections.Generic;

namespace Game.Player.Expedition
{
	public class ExpeditionGetEventArgs
	{
		public uint SID { get; set; }

		public uint EID { get; set; }

		public uint LV { get; set; }

		public uint LUCK { get; set; }

		public uint CRate { get; set; }

		public uint EXP { get; set; }

		public uint SuccessMode { get; set; }

		public List<uint> GetDatas { get; set; }

		public List<uint> RewardDatas { get; set; }
	}
}
