using System.Collections.Generic;

namespace Game.Player.Gm
{
	public sealed class ServerGmCmdRecvEventArgs
	{
		public string Cmd { get; set; }

		public bool Success { get; set; }

		public List<string> Inputs { get; set; }

		public List<string> Outputs { get; set; }
	}
}
