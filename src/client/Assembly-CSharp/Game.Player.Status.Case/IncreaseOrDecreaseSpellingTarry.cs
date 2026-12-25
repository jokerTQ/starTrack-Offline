using Game.Player.Common;

namespace Game.Player.Status.Case
{
	public class IncreaseOrDecreaseSpellingTarry : Basic
	{
		private bool _addition;

		public ElementType SkillElement => (ElementType)status.GetCaseParam(1);

		public int DelayRate
		{
			get
			{
				int caseParam = status.GetCaseParam(2);
				return (!_addition) ? (-caseParam) : caseParam;
			}
		}

		public IncreaseOrDecreaseSpellingTarry(Status status, bool addition)
			: base(status)
		{
			_addition = addition;
		}
	}
}
