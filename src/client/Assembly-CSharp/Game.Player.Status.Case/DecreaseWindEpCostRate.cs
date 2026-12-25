using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseWindEpCostRate : IncreaseOrDecreaseAttr
	{
		public DecreaseWindEpCostRate(Status status)
			: base(status, RoleAttribute.WindEpCostRate, addition: false)
		{
		}
	}
}
