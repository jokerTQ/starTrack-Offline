using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseFireAdd : IncreaseOrDecreaseAttr
	{
		public IncreaseFireAdd(Status status)
			: base(status, RoleAttribute.FireAdd, addition: true)
		{
		}
	}
}
