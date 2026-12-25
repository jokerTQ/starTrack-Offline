using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseSpaceAdd : IncreaseOrDecreaseAttr
	{
		public IncreaseSpaceAdd(Status status)
			: base(status, RoleAttribute.SpaceAdd, addition: true)
		{
		}
	}
}
