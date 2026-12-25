using System.Collections.Generic;

namespace Game.Player.Gm
{
	public sealed class ClientGmCmdExecEventArgs
	{
		public string Cmd { get; set; }

		public List<string> Inputs { get; set; }
	}
}
