namespace Game.Player.Session
{
	public class SessionLoggedInEventArgs
	{
		public string ClientVersion { get; set; }

		public string ServerVersion { get; set; }

		public bool VersionCompatible { get; set; }
	}
}
