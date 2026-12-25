using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseHit : IncreaseOrDecreaseAttr
	{
		public IncreaseHit(Status status)
			: base(status, RoleAttribute.Hit, addition: true)
		{
		}
	}
}
