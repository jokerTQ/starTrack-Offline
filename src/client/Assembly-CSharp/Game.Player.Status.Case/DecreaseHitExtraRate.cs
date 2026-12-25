using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseHitExtraRate : IncreaseOrDecreaseAttr
	{
		public DecreaseHitExtraRate(Status status)
			: base(status, RoleAttribute.HitExtraRate, addition: false)
		{
		}
	}
}
