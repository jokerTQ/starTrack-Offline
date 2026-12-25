using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseWindAdd : IncreaseOrDecreaseAttr
	{
		public IncreaseWindAdd(Status status)
			: base(status, RoleAttribute.WindAdd, addition: true)
		{
		}
	}
}
