using System.Collections.Generic;
using Newtonsoft.Json;

namespace Game.Pandora
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class PandoraLocalData
	{
		[JsonProperty("pandoraLocalData")]
		public Dictionary<string, PandoraNotifiers> pandoraLocalData = new Dictionary<string, PandoraNotifiers>();
	}
}
