using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class LoseEp : GainOrLoseAttr
	{
		public LoseEp(Status status)
			: base(status, RoleAttribute.Ep, addition: false)
		{
		}
	}
}
