using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseDex : IncreaseOrDecreaseAttr
	{
		public DecreaseDex(Status status)
			: base(status, RoleAttribute.Dex, addition: false)
		{
		}
	}
}
