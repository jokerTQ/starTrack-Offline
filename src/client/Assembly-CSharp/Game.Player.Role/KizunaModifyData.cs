using System.Collections.Generic;
using Newtonsoft.Json;

namespace Game.Player.Role
{
	[JsonObject(MemberSerialization.OptIn)]
	public class KizunaModifyData
	{
		[JsonProperty("role_uid")]
		public string uid;

		[JsonProperty("old_members")]
		public List<string> oldMembers;

		[JsonProperty("new_members")]
		public List<string> newMembers;

		[JsonProperty("score_list")]
		public List<int> scoreList;

		[JsonProperty("group_id_list")]
		public List<int> groupIDList;
	}
}
