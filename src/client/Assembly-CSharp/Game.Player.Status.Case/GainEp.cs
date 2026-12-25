using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class GainEp : GainOrLoseAttr
	{
		public GainEp(Status status)
			: base(status, RoleAttribute.Ep, addition: true)
		{
		}
	}
}
