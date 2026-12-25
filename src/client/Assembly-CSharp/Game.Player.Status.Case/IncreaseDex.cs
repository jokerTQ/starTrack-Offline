using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseDex : IncreaseOrDecreaseAttr
	{
		public IncreaseDex(Status status)
			: base(status, RoleAttribute.Dex, addition: true)
		{
		}
	}
}
