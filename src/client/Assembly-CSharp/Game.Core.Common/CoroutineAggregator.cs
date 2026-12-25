using System.Collections.Generic;
using MovementEffects;
using UnityEngine;

namespace Game.Core.Common
{
	public sealed class CoroutineAggregator : CBaseSmallObj
	{
		private class CoroutinePriorityComparer : IComparer<int>
		{
			private static CoroutinePriorityComparer _comm;

			public static CoroutinePriorityComparer CommInst
			{
				get
				{
					if (_comm == null)
					{
						_comm = new CoroutinePriorityComparer();
					}
					return _comm;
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

		[SerializeField]
		private SortedDictionary<int, List<IEnumerator<float>>> _priorityCoroutines;

		private int _nowPriority;

		private int _stopAtPriority;

		public string IdentifyName { get; private set; }

		public bool IsExecuting { get; private set; }

		public bool IsExecuted { get; private set; }

		public float Progress
		{
			get
			{
				if (NumCoroutineToExecute > 0)
				{
					return (float)NumCoroutineExecuted / (float)NumCoroutineToExecute;
				}
				return 1f;
			}
		}

		public int NumCoroutineToExecute { get; private set; }

		public int NumCoroutineExecuted { get; private set; }

		public static CoroutineAggregator Create(string strName = null)
		{
			CoroutineAggregator coroutineAggregator = ScriptableObject.CreateInstance<CoroutineAggregator>();
			coroutineAggregator.IdentifyName = ((strName != null) ? strName : string.Empty);
			coroutineAggregator._priorityCoroutines = new SortedDictionary<int, List<IEnumerator<float>>>(CoroutinePriorityComparer.CommInst);
			coroutineAggregator.NumCoroutineToExecute = 0;
			coroutineAggregator.NumCoroutineExecuted = 0;
			return coroutineAggregator;
		}

		protected override void OnDestroy()
		{
			if (_priorityCoroutines != null)
			{
				foreach (List<IEnumerator<float>> value in _priorityCoroutines.Values)
				{
					if (value == null || value.Count <= 0)
					{
						continue;
					}
					for (int num = value.Count - 1; num >= 0; num--)
					{
						if (value[num] != null)
						{
							value[num].Dispose();
						}
					}
					value.Clear();
				}
				_priorityCoroutines.Clear();
				_priorityCoroutines = null;
			}
			base.OnDestroy();
		}

		public void AddCoroutine(IEnumerator<float> coroutine, int priority = 0)
		{
			if (!IsExecuting && !IsExecuted)
			{
				if (!_priorityCoroutines.ContainsKey(priority))
				{
					_priorityCoroutines[priority] = new List<IEnumerator<float>>(1);
				}
				_priorityCoroutines[priority].Add(coroutine);
				NumCoroutineToExecute++;
			}
		}

		public IEnumerator<float> ExecuteAll(bool DestroyOnFinish = false)
		{
			if (IsExecuting || IsExecuted)
			{
				yield break;
			}
			IsExecuting = true;
			_stopAtPriority = int.MaxValue;
			_nowPriority = 0;
			using (SortedDictionary<int, List<IEnumerator<float>>>.Enumerator tEnu = _priorityCoroutines.GetEnumerator())
			{
				while (tEnu.MoveNext())
				{
					_nowPriority = tEnu.Current.Key;
					while (_nowPriority <= _stopAtPriority)
					{
						bool needToWait = false;
						for (int i = 0; i < tEnu.Current.Value.Count; i++)
						{
							if (tEnu.Current.Value[i] != null)
							{
								if (!tEnu.Current.Value[i].MoveNext())
								{
									tEnu.Current.Value[i] = null;
									NumCoroutineExecuted++;
								}
								else
								{
									needToWait = true;
								}
							}
						}
						if (needToWait)
						{
							yield return Timing.WaitForOneFrame;
							continue;
						}
						break;
					}
				}
			}
			IsExecuting = false;
			IsExecuted = true;
			if (DestroyOnFinish)
			{
				Object.Destroy(this);
			}
		}

		public void StopAfterPriority()
		{
			_stopAtPriority = _nowPriority;
		}
	}
}
