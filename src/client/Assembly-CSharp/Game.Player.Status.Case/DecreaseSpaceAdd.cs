using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseSpaceAdd : IncreaseOrDecreaseAttr
	{
		public DecreaseSpaceAdd(Status status)
			: base(status, RoleAttribute.SpaceAdd, addition: false)
		{
		}
	}
}
