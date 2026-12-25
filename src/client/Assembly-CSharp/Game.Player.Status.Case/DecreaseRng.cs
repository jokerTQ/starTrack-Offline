using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseRng : IncreaseOrDecreaseAttr
	{
		public DecreaseRng(Status status)
			: base(status, RoleAttribute.Rng, addition: false)
		{
		}
	}
}
