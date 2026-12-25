namespace Dungeon2.Edit
{
	public static class EntranceUtil
	{
		public static EntranceType GetCorrespondEntranceType(EntranceType type)
		{
			switch (type)
			{
			case EntranceType.Entrance0:
				return EntranceType.Entrance1;
			case EntranceType.Entrance1:
				return EntranceType.Entrance0;
			default:
				return EntranceType.None;
			}
		}
	}
}
