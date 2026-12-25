using Game.Player.Common;

namespace Game.Player.Status.Case
{
	public class IncreaseOrDecreaseSkillTarry : Basic
	{
		private bool _addition;

		public SkillType SkillType => (SkillType)status.GetCaseParam(1);

		public ElementType SkillElement => (ElementType)status.GetCaseParam(2);

		public int DelayRate
		{
			get
			{
				int caseParam = status.GetCaseParam(3);
				return (!_addition) ? (-caseParam) : caseParam;
			}
		}

		public IncreaseOrDecreaseSkillTarry(Status status, bool addition)
			: base(status)
		{
			_addition = addition;
		}
	}
}
