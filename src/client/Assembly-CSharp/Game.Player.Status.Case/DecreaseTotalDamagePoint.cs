using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseTotalDamagePoint : IncreaseOrDecreaseAttr
	{
		public DecreaseTotalDamagePoint(Status status)
			: base(status, RoleAttribute.TotalDamagePoint, addition: false)
		{
		}
	}
}
