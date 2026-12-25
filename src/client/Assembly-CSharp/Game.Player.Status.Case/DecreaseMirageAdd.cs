using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseMirageAdd : IncreaseOrDecreaseAttr
	{
		public DecreaseMirageAdd(Status status)
			: base(status, RoleAttribute.MirageAdd, addition: false)
		{
		}
	}
}
