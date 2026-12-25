using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseExpExtra : IncreaseOrDecreaseAttr
	{
		public DecreaseExpExtra(Status status)
			: base(status, RoleAttribute.ExpExtra, addition: false)
		{
		}
	}
}
