using Newtonsoft.Json;

namespace Game.Player.General
{
	[JsonObject(MemberSerialization.OptIn)]
	public sealed class LoginServer
	{
		[JsonProperty("web_url")]
		public string webURL;

		[JsonProperty("patch_server")]
		public string patchServer;

		[JsonProperty("login_server")]
		public string loginServer;
	}
}
