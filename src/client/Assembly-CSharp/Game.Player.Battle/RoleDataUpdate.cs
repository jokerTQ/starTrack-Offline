using System;
using System.Collections.Generic;
using Game.Core.Common.Json;
using Game.Player.Role;
using Newtonsoft.Json;

namespace Game.Player.Battle
{
	[JsonObject(MemberSerialization.OptIn)]
	public class RoleDataUpdate : IDisposable
	{
		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("role_update")]
		public Dictionary<int, RoleUpdate> roleUpdate;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("role_update_by_status")]
		public Dictionary<int, RoleUpdateByStatusSync> roleUpdateByStatus;

		public void Dispose()
		{
			roleUpdate.Clear();
			roleUpdate = null;
			foreach (RoleUpdateByStatusSync value in roleUpdateByStatus.Values)
			{
				value.Dispose();
			}
			roleUpdateByStatus.Clear();
			roleUpdateByStatus = null;
		}
	}
}
