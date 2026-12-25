using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseTotalDamageRate : IncreaseOrDecreaseAttr
	{
		public DecreaseTotalDamageRate(Status status)
			: base(status, RoleAttribute.TotalDamageRate, addition: false)
		{
		}
	}
}
