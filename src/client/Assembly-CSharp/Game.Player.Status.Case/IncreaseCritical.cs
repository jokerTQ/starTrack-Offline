using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseCritical : IncreaseOrDecreaseAttr
	{
		public IncreaseCritical(Status status)
			: base(status, RoleAttribute.Critical, addition: true)
		{
		}
	}
}
