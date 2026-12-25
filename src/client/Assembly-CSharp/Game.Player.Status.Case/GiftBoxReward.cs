namespace Game.Player.Status.Case
{
	public class GiftBoxReward : Basic
	{
		public int GiftId => status.GetCaseParam(1);

		public GiftBoxReward(Status status)
			: base(status)
		{
		}
	}
}
