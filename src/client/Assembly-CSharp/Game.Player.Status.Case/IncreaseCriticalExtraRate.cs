using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseCriticalExtraRate : IncreaseOrDecreaseAttr
	{
		public IncreaseCriticalExtraRate(Status status)
			: base(status, RoleAttribute.CriticalExtraRate, addition: true)
		{
		}
	}
}
