using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseAts : IncreaseOrDecreaseAttr
	{
		public IncreaseAts(Status status)
			: base(status, RoleAttribute.Ats, addition: true)
		{
		}
	}
}
