using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseCriticalExtraRate : IncreaseOrDecreaseAttr
	{
		public DecreaseCriticalExtraRate(Status status)
			: base(status, RoleAttribute.CriticalExtraRate, addition: false)
		{
		}
	}
}
