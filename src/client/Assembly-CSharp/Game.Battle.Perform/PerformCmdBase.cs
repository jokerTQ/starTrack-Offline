namespace Game.Battle.Perform
{
	public abstract class PerformCmdBase
	{
		protected bool _isNeedQuick;

		public bool IsEnd { get; private set; }

		public bool IsNeedQuick
		{
			get
			{
				return _isNeedQuick;
			}
			set
			{
				_isNeedQuick = value;
			}
		}

		public PerformCmdBase()
		{
		}

		public void Execute()
		{
			OnDataUpdate();
			OnExecute();
		}

		public void ExecuteResult()
		{
			OnDataUpdate();
			ToResult();
		}

		protected abstract void OnDataUpdate();

		protected abstract void OnExecute();

		protected abstract void ToResult();

		protected virtual void OnPlayEnd()
		{
		}

		protected void PlayEnd()
		{
			IsEnd = true;
			OnPlayEnd();
		}
	}
}
