using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseHpMax : IncreaseOrDecreaseAttr
	{
		public DecreaseHpMax(Status status)
			: base(status, RoleAttribute.MaxHp, addition: false)
		{
		}
	}
}
