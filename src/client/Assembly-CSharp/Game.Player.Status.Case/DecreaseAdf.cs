using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseAdf : IncreaseOrDecreaseAttr
	{
		public DecreaseAdf(Status status)
			: base(status, RoleAttribute.Adf, addition: false)
		{
		}
	}
}
