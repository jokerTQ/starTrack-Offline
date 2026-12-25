using Game.Player.Common;

namespace Game.Player.Status.Case
{
	public class IncreaseOrDecreaseElementBeingDamaged : Basic
	{
		private bool _addition;

		public ElementType Element => (ElementType)status.GetCaseParam(1);

		public int Value
		{
			get
			{
				int caseParam = status.GetCaseParam(2);
				return (!_addition) ? (-caseParam) : caseParam;
			}
		}

		public IncreaseOrDecreaseElementBeingDamaged(Status status, bool addition)
			: base(status)
		{
			_addition = addition;
		}
	}
}
