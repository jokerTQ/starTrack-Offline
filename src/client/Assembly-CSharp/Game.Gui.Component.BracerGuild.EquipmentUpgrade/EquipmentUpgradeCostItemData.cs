namespace Game.Gui.Component.BracerGuild.EquipmentUpgrade
{
	public class EquipmentUpgradeCostItemData
	{
		public UpgradeCostItemType UpgradeCostItemType;

		public int Id;

		public int Own;

		public int Cost;

		public void Set(UpgradeCostItemType type, int id, int own, int cost)
		{
			UpgradeCostItemType = type;
			Id = id;
			Own = own;
			Cost = cost;
		}

		public void Add(EquipmentUpgradeCostItemData data)
		{
			Cost += data.Cost;
		}

		public void Reduce(EquipmentUpgradeCostItemData data)
		{
			Cost -= data.Cost;
		}

		public bool IsEnough()
		{
			return Own >= Cost;
		}

		private void Add(int cost)
		{
			Cost += cost;
		}
	}
}
