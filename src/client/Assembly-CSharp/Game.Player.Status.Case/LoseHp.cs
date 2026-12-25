using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class LoseHp : GainOrLoseAttr
	{
		public LoseHp(Status status)
			: base(status, RoleAttribute.Hp, addition: false)
		{
		}
	}
}
