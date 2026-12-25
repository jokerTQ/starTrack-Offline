using Game.Player.Common;

namespace Game.Player.Status.Case
{
	public class DamageConvertToEp : Basic
	{
		public ValueType ValueType => (ValueType)status.GetCaseParam(0);

		public int Value => status.GetCaseParam(1);

		public DamageConvertToEp(Status status)
			: base(status)
		{
		}
	}
}
