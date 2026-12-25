namespace Game.Common.Checker
{
	public class ItemArgs
	{
		public int ItemId { get; private set; }

		public int Amount { get; private set; }

		public int ItemContentID { get; private set; }

		public ItemArgs(int itemId, int amount, int contentID)
		{
			ItemId = itemId;
			Amount = amount;
			ItemContentID = contentID;
		}
	}
}
