using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseExpExtraRate : IncreaseOrDecreaseAttr
	{
		public DecreaseExpExtraRate(Status status)
			: base(status, RoleAttribute.ExpExtraRate, addition: false)
		{
		}
	}
}
