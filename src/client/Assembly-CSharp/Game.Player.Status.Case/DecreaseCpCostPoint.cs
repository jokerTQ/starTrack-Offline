using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseCpCostPoint : IncreaseOrDecreaseAttr
	{
		public DecreaseCpCostPoint(Status status)
			: base(status, RoleAttribute.CpCostPoint, addition: false)
		{
		}
	}
}
