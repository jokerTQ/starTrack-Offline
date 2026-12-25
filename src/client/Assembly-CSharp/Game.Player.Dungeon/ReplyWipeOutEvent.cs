using Game.Common;

namespace Game.Player.Dungeon
{
	public class ReplyWipeOutEvent
	{
		public GiftBoxResultInfo Info { get; private set; }

		public ReplyWipeOutEvent()
		{
			Info = GiftBoxResultInfo.Empty;
		}

		public ReplyWipeOutEvent(GiftBoxResultInfo info)
		{
			Info = info;
		}
	}
}
