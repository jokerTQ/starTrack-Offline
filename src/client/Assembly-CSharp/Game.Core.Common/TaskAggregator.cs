using System;
using System.Collections;
using System.Collections.Generic;
using TitanUtil;

namespace Game.Core.Common
{
	public sealed class TaskAggregator
	{
		public sealed class TaskAggregatorProgress
		{
			public int NumTaskToExecuteAtCurrPriority { get; set; }

			public int NumTaskExecutedAtCurrPriority { get; set; }

			public int NumTaskToExecute { get; set; }

			public int NumTaskExecuted { get; set; }

			public float Progress
			{
				get
				{
					if (NumTaskToExecute > 0)
					{
						return (float)NumTaskExecuted / (float)NumTaskToExecute;
					}
					return 1f;
				}
			}

			public TaskAggregatorProgress()
			{
				NumTaskToExecuteAtCurrPriority = 0;
				NumTaskExecutedAtCurrPriority = 0;
				NumTaskToExecute = 0;
				NumTaskExecuted = 0;
			}

			public bool IsCurrPriorityDone()
			{
				return NumTaskExecutedAtCurrPriority == NumTaskToExecuteAtCurrPriority;
			}

			public bool IsAllDone()
			{
				return NumTaskExecuted == NumTaskToExecute;
			}
		}

		public sealed class Task
		{
			public delegate void TaskEventHandler(Task task);

			private TaskHandle _handle;

			public TaskAggregatorProgress AggregatorProgress { get; private set; }

			public TaskFunc Func { get; private set; }

			public object[] Args { get; private set; }

			public TaskState State { get; private set; }

			private event TaskEventHandler TaskEvent;

			public Task(TaskAggregatorProgress aggregatorProgress, TaskFunc func, params object[] args)
			{
				_handle = new TaskHandle(this);
				AggregatorProgress = aggregatorProgress;
				Func = func;
				Args = args;
				State = TaskState.NotExecuted;
			}

			public void Execute()
			{
				if (State == TaskState.NotExecuted)
				{
					State = TaskState.Executing;
					Func(_handle, Args);
				}
			}

			public void Done()
			{
				if (State == TaskState.Executing)
				{
					State = TaskState.Executed;
					this.TaskEvent(this);
				}
			}

			public void RegisterTaskEventHandler(TaskEventHandler handler)
			{
				this.TaskEvent = (TaskEventHandler)Delegate.Combine(this.TaskEvent, handler);
			}

			public void DeregisterTaskEventHandler(TaskEventHandler handler)
			{
				this.TaskEvent = (TaskEventHandler)Delegate.Remove(this.TaskEvent, handler);
			}
		}

		private class TaskPriorityComparer : IComparer<int>
		{
			private static TaskPriorityComparer _inst;

			internal static TaskPriorityComparer CommInst
			{
				get
				{
					if (_inst == null)
					{
						_inst = new TaskPriorityComparer();
					}
					return _inst;
				}
			}

			public int Compare(int x, int y)
			{
				if (x < y)
				{
					return -1;
				}
				if (x > y)
				{
					return 1;
				}
				return 0;
			}
		}

		public delegate void TaskFunc(TaskHandle handle, params object[] args);

		public delegate void CbExecuteAllTasks(params object[] args);

		private TaskAggregatorProgress _progress;

		private SortedDictionary<int, List<Task>> _priorityTasks;

		private Queue _priorityQueue;

		private CbExecuteAllTasks _cb;

		private object[] _cbArgs;

		public bool IsExecuting { get; private set; }

		public bool IsExecuted { get; private set; }

		public TaskAggregator()
		{
			_progress = new TaskAggregatorProgress();
			_priorityTasks = new SortedDictionary<int, List<Task>>(TaskPriorityComparer.CommInst);
			_priorityQueue = new Queue();
			_cb = null;
			_cbArgs = null;
			IsExecuting = false;
			IsExecuted = false;
		}

		public void AddTask(TaskFunc func, int priority, params object[] args)
		{
			if (!IsExecuting && !IsExecuted)
			{
				if (!_priorityTasks.ContainsKey(priority))
				{
					_priorityTasks[priority] = new List<Task>(1);
				}
				_priorityTasks[priority].Add(new Task(_progress, func, args));
				_progress.NumTaskToExecute++;
			}
		}

		public void ExecuteAll(CbExecuteAllTasks cb, params object[] args)
		{
			if (IsExecuting || IsExecuted)
			{
				return;
			}
			IsExecuting = true;
			_cb = cb;
			_cbArgs = args;
			if (_progress.NumTaskToExecute == 0)
			{
				OnAllTasksExecuted();
				return;
			}
			using (SortedDictionary<int, List<Task>>.KeyCollection.Enumerator enumerator = _priorityTasks.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					_priorityQueue.Enqueue(enumerator.Current);
				}
			}
			ExecuteNextPriority();
		}

		private void ExecuteNextPriority()
		{
			if (_priorityQueue.Count != 0)
			{
				int key = (int)_priorityQueue.Dequeue();
				List<Task> list = _priorityTasks[key];
				_progress.NumTaskToExecuteAtCurrPriority = list.Count;
				_progress.NumTaskExecutedAtCurrPriority = 0;
				for (int i = 0; i < list.Count; i++)
				{
					Task task = list[i];
					task.RegisterTaskEventHandler(OnTaskExecuted);
					task.Execute();
				}
			}
		}

		private void OnTaskExecuted(Task task)
		{
			if (IsExecuting && !IsExecuted)
			{
				_progress.NumTaskExecutedAtCurrPriority++;
				_progress.NumTaskExecuted++;
				if (_progress.IsCurrPriorityDone())
				{
					ExecuteNextPriority();
				}
				if (_progress.IsAllDone())
				{
					OnAllTasksExecuted();
				}
			}
		}

		private void OnAllTasksExecuted()
		{
			if (!IsExecuting || IsExecuted || !_progress.IsAllDone())
			{
				return;
			}
			IsExecuting = false;
			IsExecuted = true;
			if (_cb == null)
			{
				return;
			}
			try
			{
				_cb(_cbArgs);
			}
			catch (Exception ex)
			{
				Log.Error("Failed to invoke user callback: {0}", ex.ToString());
			}
		}
	}
}
