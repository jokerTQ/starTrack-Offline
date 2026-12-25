using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseStr : IncreaseOrDecreaseAttr
	{
		public DecreaseStr(Status status)
			: base(status, RoleAttribute.Str, addition: false)
		{
		}
	}
}
