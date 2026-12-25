using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseTotalDamageRate : IncreaseOrDecreaseAttr
	{
		public IncreaseTotalDamageRate(Status status)
			: base(status, RoleAttribute.TotalDamageRate, addition: true)
		{
		}
	}
}
