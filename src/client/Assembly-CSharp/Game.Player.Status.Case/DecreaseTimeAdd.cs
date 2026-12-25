using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseTimeAdd : IncreaseOrDecreaseAttr
	{
		public DecreaseTimeAdd(Status status)
			: base(status, RoleAttribute.TimeAdd, addition: false)
		{
		}
	}
}
