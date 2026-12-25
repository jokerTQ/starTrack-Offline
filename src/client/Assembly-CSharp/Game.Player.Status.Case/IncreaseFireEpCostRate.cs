using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseFireEpCostRate : IncreaseOrDecreaseAttr
	{
		public IncreaseFireEpCostRate(Status status)
			: base(status, RoleAttribute.FireEpCostRate, addition: true)
		{
		}
	}
}
