using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseExpExtraRate : IncreaseOrDecreaseAttr
	{
		public IncreaseExpExtraRate(Status status)
			: base(status, RoleAttribute.ExpExtraRate, addition: true)
		{
		}
	}
}
