namespace Game.Player.Status.Case
{
	public abstract class GainOrLoseDelay : Basic
	{
		private bool _addition;

		public int Value
		{
			get
			{
				int caseParam = status.GetCaseParam(0);
				return (!_addition) ? (-caseParam) : caseParam;
			}
		}

		public override int TickCounterCap => -1;

		public GainOrLoseDelay(Status status, bool addition)
			: base(status)
		{
			_addition = addition;
		}
	}
}
