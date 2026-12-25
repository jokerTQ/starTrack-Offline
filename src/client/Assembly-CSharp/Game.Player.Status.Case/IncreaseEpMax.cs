using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseEpMax : IncreaseOrDecreaseAttr
	{
		public IncreaseEpMax(Status status)
			: base(status, RoleAttribute.MaxEp, addition: true)
		{
		}
	}
}
