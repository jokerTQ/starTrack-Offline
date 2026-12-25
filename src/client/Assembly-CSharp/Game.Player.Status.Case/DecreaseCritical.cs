using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseCritical : IncreaseOrDecreaseAttr
	{
		public DecreaseCritical(Status status)
			: base(status, RoleAttribute.Critical, addition: false)
		{
		}
	}
}
