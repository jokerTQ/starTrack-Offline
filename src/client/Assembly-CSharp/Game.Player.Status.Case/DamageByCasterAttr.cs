using Game.Player.Role;

namespace Game.Player.Status.Case
{
	public class DamageByCasterAttr : Basic
	{
		public RoleAttribute ItemType => (RoleAttribute)status.GetCaseParam(0);

		public int DamageRate => status.GetCaseParam(1);

		public override int TickCounterCap => -1;

		public DamageByCasterAttr(Status status)
			: base(status)
		{
		}
	}
}
