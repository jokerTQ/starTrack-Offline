using Game.Player.Common;

namespace Game.Player.Status.Case
{
	public class DamageConvertToEpPassive : Basic
	{
		public ValueType ValueType => (ValueType)status.GetCaseParam(1);

		public int Value => status.GetCaseParam(2);

		public DamageConvertToEpPassive(Status status)
			: base(status)
		{
		}
	}
}
