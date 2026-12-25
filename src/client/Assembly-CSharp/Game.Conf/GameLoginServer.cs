using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Conf
{
	public class GameLoginServer
	{
		[JsonProperty("currency")]
		[JsonConverter(typeof(LuaTableConverter))]
		private Dictionary<int, int> _currencies;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("item")]
		private Dictionary<int, int> _items;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("role")]
		private Dictionary<int, int> _roles;
	}
}
