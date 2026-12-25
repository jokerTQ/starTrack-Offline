using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseRng : IncreaseOrDecreaseAttr
	{
		public IncreaseRng(Status status)
			: base(status, RoleAttribute.Rng, addition: true)
		{
		}
	}
}
