using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseMov : IncreaseOrDecreaseAttr
	{
		public IncreaseMov(Status status)
			: base(status, RoleAttribute.Mov, addition: true)
		{
		}
	}
}
