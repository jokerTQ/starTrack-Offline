using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseAgl : IncreaseOrDecreaseAttr
	{
		public DecreaseAgl(Status status)
			: base(status, RoleAttribute.Agl, addition: false)
		{
		}
	}
}
