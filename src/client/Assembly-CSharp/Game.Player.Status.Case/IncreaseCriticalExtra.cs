using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseCriticalExtra : IncreaseOrDecreaseAttr
	{
		public IncreaseCriticalExtra(Status status)
			: base(status, RoleAttribute.CriticalExtra, addition: true)
		{
		}
	}
}
