using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Dungeon
{
	public class ResultData
	{
		[JsonProperty("50")]
		private List<int> _mob;

		[JsonProperty("51")]
		private List<int> _salvage;

		[JsonProperty("52")]
		private List<int> _quest;

		[JsonProperty("53")]
		private List<int> _boss;

		[JsonProperty("54")]
		private List<int> _continue;

		[JsonProperty("55")]
		private List<int> _perfect;

		[JsonProperty("56")]
		private List<int> _trapInteract;

		[JsonProperty("60")]
		private List<List<int>> _itemLost;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("91")]
		private Dictionary<int, int> _currencies;

		[JsonProperty("92")]
		[JsonConverter(typeof(LuaTableConverter))]
		private Dictionary<int, int> _items;

		[JsonProperty("93")]
		[JsonConverter(typeof(LuaTableConverter))]
		private Dictionary<int, int> _roles;

		public List<int> Mob => _mob;

		public List<int> Salvage => _salvage;

		public List<int> Quest => _quest;

		public List<int> Boss => _boss;

		public List<int> Continue => _continue;

		public List<int> Perfect => _perfect;

		public List<int> TrapInteract => _trapInteract;

		public List<List<int>> ItemLost => _itemLost;

		public Dictionary<int, int> Currencies => _currencies;

		public Dictionary<int, int> Items => _items;

		public Dictionary<int, int> Roles => _roles;

		public override string ToString()
		{
			return $"[ResultData: Mob={Mob}, Salvage={Salvage}, Quest={Quest}, Boss={Boss}, Continue={Continue}, Perfect={Perfect}, TrapInteract={TrapInteract}, ItemLost={ItemLost}, Currencies={Currencies}, Items={Items}, Roles={Roles}]";
		}
	}
}
