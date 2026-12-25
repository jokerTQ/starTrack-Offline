using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseWaterEpCostRate : IncreaseOrDecreaseAttr
	{
		public IncreaseWaterEpCostRate(Status status)
			: base(status, RoleAttribute.WaterEpCostRate, addition: true)
		{
		}
	}
}
