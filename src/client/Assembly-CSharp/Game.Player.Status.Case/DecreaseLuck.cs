using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseLuck : IncreaseOrDecreaseAttr
	{
		public DecreaseLuck(Status status)
			: base(status, RoleAttribute.Luck, addition: false)
		{
		}
	}
}
