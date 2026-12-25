using Game.Player.Common;

namespace Game.Player.Status.Case
{
	public class DamageConvertToHpPassive : Basic
	{
		public ValueType ValueType => (ValueType)status.GetCaseParam(1);

		public int Value => status.GetCaseParam(2);

		public DamageConvertToHpPassive(Status status)
			: base(status)
		{
		}
	}
}
