using Game.Design;

namespace Game.Player.Status.Case
{
	public abstract class StatusCaseHandlerBase
	{
		protected Status status;

		protected R_DesignStatusRow Row => RTDesignUtil.StatusForm.GetRow(status.Id);

		public virtual StatusIcon Icon => Row.Icon;

		public virtual int TickCounterCap => -1;

		public StatusCaseHandlerBase(Status status)
		{
			this.status = status;
		}

		public virtual bool HasIcon()
		{
			return Row.HasIcon();
		}

		public virtual int GetCaseParam(int i, int v)
		{
			return v;
		}
	}
}
