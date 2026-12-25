namespace Game.Player.Dungeon
{
	public class PlayerTransportEvent
	{
		public int TargetUid { get; private set; }

		public PlayerTransportEvent(int targetUid)
		{
			TargetUid = targetUid;
		}
	}
}
