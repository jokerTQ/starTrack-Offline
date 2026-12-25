using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseHpMax : IncreaseOrDecreaseAttr
	{
		public IncreaseHpMax(Status status)
			: base(status, RoleAttribute.MaxHp, addition: true)
		{
		}
	}
}
