using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseWaterEpCostRate : IncreaseOrDecreaseAttr
	{
		public DecreaseWaterEpCostRate(Status status)
			: base(status, RoleAttribute.WaterEpCostRate, addition: false)
		{
		}
	}
}
