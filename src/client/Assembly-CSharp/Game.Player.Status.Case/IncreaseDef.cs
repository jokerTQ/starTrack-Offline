using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseDef : IncreaseOrDecreaseAttr
	{
		public IncreaseDef(Status status)
			: base(status, RoleAttribute.Def, addition: true)
		{
		}
	}
}
