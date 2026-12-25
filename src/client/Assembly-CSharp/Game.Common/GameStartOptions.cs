using System.Collections.Specialized;
using CommandLine;

namespace Game.Common
{
	public class GameStartOptions
	{
		public NameValueCollection RawOptions { get; set; }

		[Option("gtype")]
		public string GamePlatformType { get; set; }

		[Option("patch")]
		public string PatchServer { get; set; }

		[Option("server")]
		public string LoginServer { get; set; }

		[Option("web")]
		public string WebServer { get; set; }

		[Option("token")]
		public string LoginToken { get; set; }

		[Option("auto")]
		public string LoginAutoEnabled { get; set; }

		[Option("selection")]
		public string LoginSelectionEnabled { get; set; }

		[Option("launcher")]
		public string LauncherUrl { get; set; }

		[Option("prepay")]
		public string PrepayUrl { get; set; }

		[Option("gamekey")]
		public string NintendoGameKey { get; set; }

		private string GetValue(string k)
		{
			if (RawOptions == null)
			{
				return string.Empty;
			}
			string[] values = RawOptions.GetValues(k);
			if (values == null || values.Length == 0)
			{
				return string.Empty;
			}
			return values[0];
		}
	}
}
