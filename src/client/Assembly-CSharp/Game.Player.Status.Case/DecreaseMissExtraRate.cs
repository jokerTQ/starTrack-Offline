using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseMissExtraRate : IncreaseOrDecreaseAttr
	{
		public DecreaseMissExtraRate(Status status)
			: base(status, RoleAttribute.MissExtraRate, addition: false)
		{
		}
	}
}
