using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseLuck : IncreaseOrDecreaseAttr
	{
		public IncreaseLuck(Status status)
			: base(status, RoleAttribute.Luck, addition: true)
		{
		}
	}
}
