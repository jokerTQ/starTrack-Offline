using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseEarthEpCostRate : IncreaseOrDecreaseAttr
	{
		public DecreaseEarthEpCostRate(Status status)
			: base(status, RoleAttribute.EarthEpCostRate, addition: false)
		{
		}
	}
}
