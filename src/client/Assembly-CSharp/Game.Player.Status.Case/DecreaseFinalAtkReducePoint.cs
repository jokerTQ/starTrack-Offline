using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseFinalAtkReducePoint : IncreaseOrDecreaseAttr
	{
		public DecreaseFinalAtkReducePoint(Status status)
			: base(status, RoleAttribute.FinalAtkReducePoint, addition: false)
		{
		}
	}
}
