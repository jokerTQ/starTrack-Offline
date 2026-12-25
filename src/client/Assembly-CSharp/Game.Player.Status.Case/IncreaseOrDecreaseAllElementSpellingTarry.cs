namespace Game.Player.Status.Case
{
	public class IncreaseOrDecreaseAllElementSpellingTarry : Basic
	{
		private bool _addition;

		public int DelayRate
		{
			get
			{
				int caseParam = status.GetCaseParam(1);
				return (!_addition) ? (-caseParam) : caseParam;
			}
		}

		public IncreaseOrDecreaseAllElementSpellingTarry(Status status, bool addition)
			: base(status)
		{
			_addition = addition;
		}
	}
}
