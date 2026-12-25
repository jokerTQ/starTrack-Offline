using Game.Player.Backpack;

namespace Game.Common.Checker
{
	public class BackpackArgs
	{
		public BackpackType BackpackType { get; private set; }

		public int BackpackTypeId { get; private set; }

		public bool Overflow { get; private set; }

		public int ContentID { get; private set; }

		public BackpackArgs(BackpackType type, bool overflow, int contentID)
		{
			BackpackType = type;
			BackpackTypeId = (int)type;
			Overflow = overflow;
			ContentID = contentID;
		}
	}
}
