using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DecreaseWaterAdd : IncreaseOrDecreaseAttr
	{
		public DecreaseWaterAdd(Status status)
			: base(status, RoleAttribute.WaterAdd, addition: false)
		{
		}
	}
}
