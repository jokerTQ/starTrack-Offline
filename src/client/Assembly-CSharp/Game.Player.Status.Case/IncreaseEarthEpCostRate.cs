using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseEarthEpCostRate : IncreaseOrDecreaseAttr
	{
		public IncreaseEarthEpCostRate(Status status)
			: base(status, RoleAttribute.EarthEpCostRate, addition: true)
		{
		}
	}
}
