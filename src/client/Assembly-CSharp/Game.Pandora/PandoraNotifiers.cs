using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Game.Pandora
{
	[Serializable]
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class PandoraNotifiers
	{
		[JsonProperty("actionDic")]
		public Dictionary<string, bool> actionDic = new Dictionary<string, bool>();

		[JsonProperty("boardDic")]
		public Dictionary<string, bool> boardDic = new Dictionary<string, bool>();
	}
}
