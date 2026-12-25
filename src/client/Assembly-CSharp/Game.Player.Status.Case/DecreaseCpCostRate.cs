using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseCpCostRate : IncreaseOrDecreaseAttr
	{
		public DecreaseCpCostRate(Status status)
			: base(status, RoleAttribute.CpCostRate, addition: false)
		{
		}
	}
}
