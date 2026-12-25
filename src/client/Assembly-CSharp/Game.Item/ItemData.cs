using System.Collections.Generic;
using Game.Player.Role;
using Newtonsoft.Json;

namespace Game.Item
{
	[JsonObject(MemberSerialization.OptIn)]
	public abstract class ItemData : CloneableBase
	{
		[JsonProperty("capacity")]
		protected int capacity;

		[JsonProperty("iid")]
		protected int iid;

		[JsonProperty("quantity")]
		protected int quantity;

		[JsonProperty("uid")]
		protected string uid;

		protected Dictionary<string, object> attrs;

		public int Capacity => capacity;

		public int Id => iid;

		public int Quantity => quantity;

		public string Uid => uid;

		~ItemData()
		{
			attrs = null;
		}
	}
}
