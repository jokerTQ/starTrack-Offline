using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseDef : IncreaseOrDecreaseAttr
	{
		public DecreaseDef(Status status)
			: base(status, RoleAttribute.Def, addition: false)
		{
		}
	}
}
