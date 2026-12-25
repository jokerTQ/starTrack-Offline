namespace Game.Player.Status.Case
{
	public class ItemBuff : Basic
	{
		public int HealingAmount => status.GetCaseParam(1);

		public int Range => status.GetCaseParam(2);

		public ItemBuff(Status status)
			: base(status)
		{
		}
	}
}
