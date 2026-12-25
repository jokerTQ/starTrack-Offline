namespace Game.Core.Common
{
	public sealed class TaskHandle
	{
		private TaskAggregator.Task _rawTask;

		public TaskState State => _rawTask.State;

		public int NumTaskToExecute => _rawTask.AggregatorProgress.NumTaskToExecute;

		public int NumTaskExecuted => _rawTask.AggregatorProgress.NumTaskExecuted;

		public float Progress => _rawTask.AggregatorProgress.Progress;

		public TaskHandle(TaskAggregator.Task rawTask)
		{
			_rawTask = rawTask;
		}

		public void Done()
		{
			_rawTask.Done();
		}
	}
}
