using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseSpd : IncreaseOrDecreaseAttr
	{
		public IncreaseSpd(Status status)
			: base(status, RoleAttribute.Spd, addition: true)
		{
		}
	}
}
