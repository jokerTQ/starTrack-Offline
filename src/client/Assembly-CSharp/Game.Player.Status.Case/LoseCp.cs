using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class LoseCp : GainOrLoseAttr
	{
		public LoseCp(Status status)
			: base(status, RoleAttribute.Cp, addition: false)
		{
		}
	}
}
