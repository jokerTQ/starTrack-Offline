using Game.Player.Backpack;

namespace Game.Player.Status.Case
{
	public class ItemRemain : Basic
	{
		public BattleGroup ItemType => (BattleGroup)status.GetCaseParam(1);

		public int RemainProbability => status.GetCaseParam(2);

		public ItemRemain(Status status)
			: base(status)
		{
		}
	}
}
