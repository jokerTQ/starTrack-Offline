using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseAdf : IncreaseOrDecreaseAttr
	{
		public IncreaseAdf(Status status)
			: base(status, RoleAttribute.Adf, addition: true)
		{
		}
	}
}
