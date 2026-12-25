using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseMiss : IncreaseOrDecreaseAttr
	{
		public DecreaseMiss(Status status)
			: base(status, RoleAttribute.Miss, addition: false)
		{
		}
	}
}
