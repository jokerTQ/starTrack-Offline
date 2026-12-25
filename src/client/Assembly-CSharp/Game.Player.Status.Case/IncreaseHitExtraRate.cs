using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseHitExtraRate : IncreaseOrDecreaseAttr
	{
		public IncreaseHitExtraRate(Status status)
			: base(status, RoleAttribute.HitExtraRate, addition: true)
		{
		}
	}
}
