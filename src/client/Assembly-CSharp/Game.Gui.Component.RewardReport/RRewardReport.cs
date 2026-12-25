namespace Game.Gui.Component.RewardReport
{
	public struct RRewardReport
	{
		public RewardReportItemType Type;

		public int ID;

		public int Amount;

		public RRewardReport(RewardReportItemType type, int id, int amount)
		{
			Type = type;
			ID = id;
			Amount = amount;
		}

		public static RRewardReport AddAmount(RRewardReport repA, RRewardReport repB)
		{
			return new RRewardReport(repA.Type, repA.ID, repA.Amount + repB.Amount);
		}
	}
}
