using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseMirageAdd : IncreaseOrDecreaseAttr
	{
		public IncreaseMirageAdd(Status status)
			: base(status, RoleAttribute.MirageAdd, addition: true)
		{
		}
	}
}
