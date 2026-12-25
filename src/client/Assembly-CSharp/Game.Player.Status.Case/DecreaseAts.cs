using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseAts : IncreaseOrDecreaseAttr
	{
		public DecreaseAts(Status status)
			: base(status, RoleAttribute.Ats, addition: false)
		{
		}
	}
}
