using System.Runtime.Serialization;
using Game.Common;
using Newtonsoft.Json;

namespace Game.Player.Role
{
	[JsonObject(MemberSerialization.OptIn)]
	public class SpellingInfo : CloneableBase
	{
		[JsonProperty("skill_id")]
		public int skillId;

		[JsonProperty("target_point")]
		public Point targetPoint;

		[JsonProperty("target_uid")]
		public string targetUid;

		[JsonProperty("target_battle_order")]
		public int targetBattleOrder;

		[OnDeserialized]
		internal void OnDeserializedMethod(StreamingContext context)
		{
			if (targetBattleOrder != 0)
			{
				targetBattleOrder--;
			}
		}
	}
}
