using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseMiss : IncreaseOrDecreaseAttr
	{
		public IncreaseMiss(Status status)
			: base(status, RoleAttribute.Miss, addition: true)
		{
		}
	}
}
