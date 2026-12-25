using Game.Player.Backpack;

namespace Game.Player.Role
{
	public class ServerReturnRoleEventArgs
	{
		public bool Success { get; set; }

		public IdentifyItems Identify_Items { get; set; }
	}
}
