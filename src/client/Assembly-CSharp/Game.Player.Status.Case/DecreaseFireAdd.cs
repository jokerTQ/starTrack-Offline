using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseFireAdd : IncreaseOrDecreaseAttr
	{
		public DecreaseFireAdd(Status status)
			: base(status, RoleAttribute.FireAdd, addition: false)
		{
		}
	}
}
