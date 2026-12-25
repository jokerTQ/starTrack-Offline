using Game.Player.Common;

namespace Game.Player.Status.Case
{
	public class DamageConvertToHp : Basic
	{
		public ValueType ValueType => (ValueType)status.GetCaseParam(0);

		public int Value => status.GetCaseParam(1);

		public DamageConvertToHp(Status status)
			: base(status)
		{
		}
	}
}
