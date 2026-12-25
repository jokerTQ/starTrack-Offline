namespace Game.Player.Status.Case
{
	public class Basic : StatusCaseHandlerBase
	{
		public override int TickCounterCap => status.GetCaseParam(0);

		public Basic(Status status)
			: base(status)
		{
		}
	}
}
