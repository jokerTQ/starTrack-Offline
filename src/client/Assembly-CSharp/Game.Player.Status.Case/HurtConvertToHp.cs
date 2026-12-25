using Game.Player.Common;

namespace Game.Player.Status.Case
{
	public class HurtConvertToHp : Basic
	{
		public ValueType ValueType => (ValueType)status.GetCaseParam(1);

		public int Value => status.GetCaseParam(2);

		public HurtConvertToHp(Status status)
			: base(status)
		{
		}
	}
}
