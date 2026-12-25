using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseHit : IncreaseOrDecreaseAttr
	{
		public DecreaseHit(Status status)
			: base(status, RoleAttribute.Hit, addition: false)
		{
		}
	}
}
