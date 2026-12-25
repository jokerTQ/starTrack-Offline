using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseCpCostRate : IncreaseOrDecreaseAttr
	{
		public IncreaseCpCostRate(Status status)
			: base(status, RoleAttribute.CpCostRate, addition: true)
		{
		}
	}
}
