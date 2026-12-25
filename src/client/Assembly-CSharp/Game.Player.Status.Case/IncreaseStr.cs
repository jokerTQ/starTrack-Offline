using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseStr : IncreaseOrDecreaseAttr
	{
		public IncreaseStr(Status status)
			: base(status, RoleAttribute.Str, addition: true)
		{
		}
	}
}
