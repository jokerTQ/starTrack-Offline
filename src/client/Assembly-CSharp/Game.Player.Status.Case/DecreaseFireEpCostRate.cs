using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseFireEpCostRate : IncreaseOrDecreaseAttr
	{
		public DecreaseFireEpCostRate(Status status)
			: base(status, RoleAttribute.FireEpCostRate, addition: false)
		{
		}
	}
}
