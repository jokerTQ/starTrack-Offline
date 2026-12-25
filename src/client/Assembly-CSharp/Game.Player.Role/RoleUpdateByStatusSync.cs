using System;
using System.Collections.Generic;
using Game.Core.Common.Json;
using Newtonsoft.Json;

namespace Game.Player.Role
{
	[JsonObject(MemberSerialization.OptIn)]
	public class RoleUpdateByStatusSync : IDisposable
	{
		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("role_update")]
		public Dictionary<RoleAttribute, RoleUpdateByStatus> roleUpdate;

		[JsonProperty("uid")]
		public string uid;

		public void Dispose()
		{
			if (roleUpdate != null)
			{
				roleUpdate.Clear();
			}
			roleUpdate = null;
		}
	}
}
