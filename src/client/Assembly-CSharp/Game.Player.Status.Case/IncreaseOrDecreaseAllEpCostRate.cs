using Game.Player.Common;

namespace Game.Player.Status.Case
{
	public class IncreaseOrDecreaseAllEpCostRate : Basic
	{
		private bool _addition;

		public ValueType ValueType => (ValueType)status.GetCaseParam(1);

		public int Value
		{
			get
			{
				int caseParam = status.GetCaseParam(2);
				return (!_addition) ? (-caseParam) : caseParam;
			}
		}

		public IncreaseOrDecreaseAllEpCostRate(Status status, bool addition)
			: base(status)
		{
			_addition = addition;
		}
	}
}
