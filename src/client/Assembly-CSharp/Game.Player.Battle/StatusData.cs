using Game.Player.Status;
using Newtonsoft.Json;

namespace Game.Player.Battle
{
	[JsonObject(MemberSerialization.OptIn)]
	public class StatusData
	{
		[JsonProperty("status_change")]
		public StatusChange statusChange;

		[JsonProperty("status")]
		public Game.Player.Status.Status status;

		public bool Add => statusChange == StatusChange.Add;

		public bool Remove => statusChange == StatusChange.Remove;

		public void Dispose()
		{
			status.Dispose();
		}
	}
}
