using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseCriticalExtra : IncreaseOrDecreaseAttr
	{
		public DecreaseCriticalExtra(Status status)
			: base(status, RoleAttribute.CriticalExtra, addition: false)
		{
		}
	}
}
