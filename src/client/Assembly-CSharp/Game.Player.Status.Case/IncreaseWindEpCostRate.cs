using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseWindEpCostRate : IncreaseOrDecreaseAttr
	{
		public IncreaseWindEpCostRate(Status status)
			: base(status, RoleAttribute.WindEpCostRate, addition: true)
		{
		}
	}
}
