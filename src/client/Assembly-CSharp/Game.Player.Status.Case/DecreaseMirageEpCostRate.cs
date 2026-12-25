using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseMirageEpCostRate : IncreaseOrDecreaseAttr
	{
		public DecreaseMirageEpCostRate(Status status)
			: base(status, RoleAttribute.MirageEpCostRate, addition: false)
		{
		}
	}
}
