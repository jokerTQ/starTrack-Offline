using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class IncreaseWaterAdd : IncreaseOrDecreaseAttr
	{
		public IncreaseWaterAdd(Status status)
			: base(status, RoleAttribute.WaterAdd, addition: true)
		{
		}
	}
}
