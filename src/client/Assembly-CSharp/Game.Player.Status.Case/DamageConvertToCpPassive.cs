using Game.Player.Common;

namespace Game.Player.Status.Case
{
	public class DamageConvertToCpPassive : Basic
	{
		public ValueType ValueType => (ValueType)status.GetCaseParam(1);

		public int Value => status.GetCaseParam(2);

		public DamageConvertToCpPassive(Status status)
			: base(status)
		{
		}
	}
}
