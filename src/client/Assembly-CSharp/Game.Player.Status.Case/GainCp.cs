using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class GainCp : GainOrLoseAttr
	{
		public GainCp(Status status)
			: base(status, RoleAttribute.Cp, addition: true)
		{
		}
	}
}
