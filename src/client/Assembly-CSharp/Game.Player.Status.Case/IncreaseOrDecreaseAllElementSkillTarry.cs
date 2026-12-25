namespace Game.Player.Status.Case
{
	public class IncreaseOrDecreaseAllElementSkillTarry : Basic
	{
		private bool _addition;

		public SkillType SkillType => (SkillType)status.GetCaseParam(1);

		public int DelayRate
		{
			get
			{
				int caseParam = status.GetCaseParam(2);
				return (!_addition) ? (-caseParam) : caseParam;
			}
		}

		public IncreaseOrDecreaseAllElementSkillTarry(Status status, bool addition)
			: base(status)
		{
			_addition = addition;
		}
	}
}
