using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseAgl : IncreaseOrDecreaseAttr
	{
		public IncreaseAgl(Status status)
			: base(status, RoleAttribute.Agl, addition: true)
		{
		}
	}
}
