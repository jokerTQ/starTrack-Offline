using Newtonsoft.Json;

namespace Game.Player.ProgressiveData
{
	public class ProgressiveData
	{
		[JsonProperty("id")]
		private int _id;

		[JsonProperty("count")]
		private int _count;

		[JsonProperty("last_update")]
		private int _lastUpdate;

		public int Id => _id;

		public int Count => _count;

		public int LastUpdate => _lastUpdate;

		public override string ToString()
		{
			return $"[ProgressiveData] id:{_id} count:{_count} last update:{_lastUpdate}";
		}
	}
}
