using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseTimeAdd : IncreaseOrDecreaseAttr
	{
		public IncreaseTimeAdd(Status status)
			: base(status, RoleAttribute.TimeAdd, addition: true)
		{
		}
	}
}
