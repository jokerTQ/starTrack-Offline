using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseTotalDamagePoint : IncreaseOrDecreaseAttr
	{
		public IncreaseTotalDamagePoint(Status status)
			: base(status, RoleAttribute.TotalDamagePoint, addition: true)
		{
		}
	}
}
