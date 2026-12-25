using System.Collections.Generic;

namespace Game.Player.Gm
{
	public sealed class ServerGmCmdSendEventArgs
	{
		public string Cmd { get; set; }

		public List<string> Inputs { get; set; }
	}
}
