namespace Game.Player.Status.Case
{
	public class ImmuneDeath : Basic
	{
		public int ItemId => status.GetCaseParam(1);

		public ImmuneDeath(Status status)
			: base(status)
		{
		}
	}
}
