namespace Game.Player.Status.Case
{
	public class IncreaseOrDecreaseRetreatRate : Basic
	{
		private bool _addition;

		public int Value
		{
			get
			{
				int caseParam = status.GetCaseParam(1);
				return (!_addition) ? (-caseParam) : caseParam;
			}
		}

		public IncreaseOrDecreaseRetreatRate(Status status, bool addition)
			: base(status)
		{
			_addition = addition;
		}
	}
}
