using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseFinalAtkReduceRate : IncreaseOrDecreaseAttr
	{
		public IncreaseFinalAtkReduceRate(Status status)
			: base(status, RoleAttribute.FinalAtkReduceRate, addition: true)
		{
		}
	}
}
