using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseFinalAtkReduceRate : IncreaseOrDecreaseAttr
	{
		public DecreaseFinalAtkReduceRate(Status status)
			: base(status, RoleAttribute.FinalAtkReduceRate, addition: false)
		{
		}
	}
}
