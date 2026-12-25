using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseCpCostPoint : IncreaseOrDecreaseAttr
	{
		public IncreaseCpCostPoint(Status status)
			: base(status, RoleAttribute.CpCostPoint, addition: true)
		{
		}
	}
}
