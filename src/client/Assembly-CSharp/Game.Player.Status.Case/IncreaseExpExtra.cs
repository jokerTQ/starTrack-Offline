using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseExpExtra : IncreaseOrDecreaseAttr
	{
		public IncreaseExpExtra(Status status)
			: base(status, RoleAttribute.ExpExtra, addition: true)
		{
		}
	}
}
