using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseFinalAtkReducePoint : IncreaseOrDecreaseAttr
	{
		public IncreaseFinalAtkReducePoint(Status status)
			: base(status, RoleAttribute.FinalAtkReducePoint, addition: true)
		{
		}
	}
}
