using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseTimeEpCostRate : IncreaseOrDecreaseAttr
	{
		public IncreaseTimeEpCostRate(Status status)
			: base(status, RoleAttribute.TimeEpCostRate, addition: true)
		{
		}
	}
}
