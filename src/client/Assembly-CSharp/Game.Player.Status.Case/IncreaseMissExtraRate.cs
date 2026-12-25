using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseMissExtraRate : IncreaseOrDecreaseAttr
	{
		public IncreaseMissExtraRate(Status status)
			: base(status, RoleAttribute.MissExtraRate, addition: true)
		{
		}
	}
}
