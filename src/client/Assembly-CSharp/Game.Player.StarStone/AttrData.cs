using Game.Design;
using Game.Player.Common;
using Game.Player.Role;
using Newtonsoft.Json;

namespace Game.Player.StarStone
{
	[JsonObject(MemberSerialization.OptIn)]
	public class AttrData
	{
		[JsonProperty("id")]
		public RoleAttribute roleAttribute;

		[JsonProperty("value_type")]
		public ValueType valueType;

		[JsonProperty("value")]
		public int value;

		[JsonProperty("add1")]
		public int add1;

		[JsonProperty("add2")]
		public int add2;

		public string GetAttrText()
		{
			return RTDesignUtil.EquipmentForm.GetAttrText(roleAttribute);
		}
	}
}
