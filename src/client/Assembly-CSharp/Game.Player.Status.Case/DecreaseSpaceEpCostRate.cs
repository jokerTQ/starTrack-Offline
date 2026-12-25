using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseSpaceEpCostRate : IncreaseOrDecreaseAttr
	{
		public DecreaseSpaceEpCostRate(Status status)
			: base(status, RoleAttribute.SpaceEpCostRate, addition: false)
		{
		}
	}
}
