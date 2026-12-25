using System;
using System.Collections.Generic;
using Game.Core.Common.Json;
using Game.Player.Currency;
using Newtonsoft.Json;

namespace Game.Player.Battle
{
	[JsonObject(MemberSerialization.OptIn)]
	public class Reward : IDisposable
	{
		[JsonObject(MemberSerialization.OptIn)]
		public class Exp
		{
			[JsonProperty("old_lv")]
			public int oldLv;

			[JsonProperty("new_lv")]
			public int newLv;

			[JsonProperty("exp")]
			public int exp;
		}

		[JsonProperty]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, int> items;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty]
		public Dictionary<CurrencyType, int> sepiths;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty]
		public Dictionary<int, Exp[]> exps;

		[JsonProperty("death")]
		public int death;

		public void Dispose()
		{
			if (items != null && items.Count > 0)
			{
				items.Clear();
			}
			items = null;
			if (sepiths != null && sepiths.Count > 0)
			{
				sepiths.Clear();
			}
			sepiths = null;
			if (exps != null && exps.Count > 0)
			{
				exps.Clear();
			}
			exps = null;
		}
	}
}
