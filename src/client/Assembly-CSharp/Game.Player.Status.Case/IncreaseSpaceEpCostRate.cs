using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseSpaceEpCostRate : IncreaseOrDecreaseAttr
	{
		public IncreaseSpaceEpCostRate(Status status)
			: base(status, RoleAttribute.SpaceEpCostRate, addition: true)
		{
		}
	}
}
