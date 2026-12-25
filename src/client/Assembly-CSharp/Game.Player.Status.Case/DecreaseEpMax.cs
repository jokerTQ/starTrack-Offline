using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseEpMax : IncreaseOrDecreaseAttr
	{
		public DecreaseEpMax(Status status)
			: base(status, RoleAttribute.MaxEp, addition: false)
		{
		}
	}
}
