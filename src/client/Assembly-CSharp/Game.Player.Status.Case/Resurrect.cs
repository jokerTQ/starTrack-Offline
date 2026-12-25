using System;

namespace Game.Player.Status.Case
{
	public class Resurrect : Basic
	{
		public ValueType HpValueType => status.GetCaseParam(0);

		public int HpValue => status.GetCaseParam(1);

		public ValueType EpValueType => status.GetCaseParam(2);

		public int EpValue => status.GetCaseParam(3);

		public ValueType CpValueType => status.GetCaseParam(4);

		public int CpValue => status.GetCaseParam(5);

		public override int TickCounterCap => -1;

		public Resurrect(Status status)
			: base(status)
		{
		}
	}
}
