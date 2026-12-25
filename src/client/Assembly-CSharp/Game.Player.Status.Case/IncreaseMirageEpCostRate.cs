using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseMirageEpCostRate : IncreaseOrDecreaseAttr
	{
		public IncreaseMirageEpCostRate(Status status)
			: base(status, RoleAttribute.MirageEpCostRate, addition: true)
		{
		}
	}
}
