using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class GainHp : GainOrLoseAttr
	{
		public GainHp(Status status)
			: base(status, RoleAttribute.Hp, addition: true)
		{
		}
	}
}
