using System.Collections.Generic;
using Newtonsoft.Json;

namespace Game.Player.RoleShop
{
	[JsonObject(MemberSerialization.OptIn)]
	public class RoleShopIdList
	{
		[JsonProperty("ids")]
		public List<int> ids;
	}
}
