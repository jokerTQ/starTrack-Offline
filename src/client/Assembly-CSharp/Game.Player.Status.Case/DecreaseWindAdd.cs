using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseWindAdd : IncreaseOrDecreaseAttr
	{
		public DecreaseWindAdd(Status status)
			: base(status, RoleAttribute.WindAdd, addition: false)
		{
		}
	}
}
