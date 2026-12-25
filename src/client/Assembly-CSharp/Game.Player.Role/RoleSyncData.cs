using System;
using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Role
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class RoleSyncData : IDisposable
	{
		[JsonProperty("roles_data")]
		[JsonConverter(typeof(LuaTableConverter))]
		public Dictionary<int, RoleData> roles;

		[JsonProperty("max_number")]
		public int maxNumber;

		[JsonProperty("additional_number")]
		public int additionalNumber;

		[JsonProperty("deployment")]
		public List<List<int>> deployment;

		[JsonProperty("craft_data")]
		public Dictionary<int, Craft> craftGroups;

		[JsonProperty("team_select")]
		public int teamSelect;

		public void Dispose()
		{
			if (roles != null && roles.Count > 0)
			{
				foreach (RoleData value in roles.Values)
				{
					value.Dispose();
				}
				roles.Clear();
			}
			roles = null;
			if (craftGroups != null && craftGroups.Count > 0)
			{
				foreach (Craft value2 in craftGroups.Values)
				{
					value2.Dispose();
				}
				craftGroups.Clear();
			}
			craftGroups = null;
		}
	}
}
