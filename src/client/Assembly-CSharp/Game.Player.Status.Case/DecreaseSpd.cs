using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseSpd : IncreaseOrDecreaseAttr
	{
		public DecreaseSpd(Status status)
			: base(status, RoleAttribute.Spd, addition: false)
		{
		}
	}
}
