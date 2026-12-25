using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseMov : IncreaseOrDecreaseAttr
	{
		public DecreaseMov(Status status)
			: base(status, RoleAttribute.Mov, addition: false)
		{
		}
	}
}
