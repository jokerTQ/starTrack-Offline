using Game.Player.Common;

namespace Game.Player.Status.Case
{
	public class DamageConvertToCp : Basic
	{
		public ValueType ValueType => (ValueType)status.GetCaseParam(0);

		public int Value => status.GetCaseParam(1);

		public DamageConvertToCp(Status status)
			: base(status)
		{
		}
	}
}
