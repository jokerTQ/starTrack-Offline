using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseTimeEpCostRate : IncreaseOrDecreaseAttr
	{
		public DecreaseTimeEpCostRate(Status status)
			: base(status, RoleAttribute.TimeEpCostRate, addition: false)
		{
		}
	}
}
