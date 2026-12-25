using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core.Common;
using MovementEffects;
using UnityEngine;

namespace Game.Core.Async
{
	public sealed class AsyncOpManager : SingletonBase<AsyncOpManager>
	{
		private class AsyncOpIdPool
		{
			private HashSet<ulong> _ids;

			private HashSet<ulong> _idsTaken;

			public ulong Size { get; private set; }

			public AsyncOpIdPool(ulong size)
			{
				_ids = new HashSet<ulong>();
				for (ulong num = 1uL; num <= size; num++)
				{
					_ids.Add(num);
				}
				_idsTaken = new HashSet<ulong>();
				Size = size;
			}

			public ulong Pop()
			{
				ulong num = _ids.FirstOrDefault();
				if (num != 0L)
				{
					_ids.Remove(num);
					_idsTaken.Add(num);
				}
				return num;
			}

			public void Push(ulong id)
			{
				if (!_ids.Contains(id))
				{
					_ids.Add(id);
				}
				if (_idsTaken.Contains(id))
				{
					_idsTaken.Remove(id);
				}
			}
		}

		private const ulong _UNMANAGED_ID = 0uL;

		public static InstanceCounterPool instanceCounterPool = new InstanceCounterPool();

		private AsyncOpIdPool _idPool;

		private Dictionary<ulong, AsyncOpBase> _opPool;

		private List<AsyncOpBase> opsToRemove = new List<AsyncOpBase>();

		public T CreateManagedAsyncOp<T>(float timeout, params object[] args) where T : AsyncOpBase
		{
			try
			{
				ulong num = _idPool.Pop();
				T val = Activator.CreateInstance(typeof(T), num, timeout) as T;
				val.Init(args);
				if (num == 0L)
				{
					val.Done(new AsyncOpException(1));
				}
				else if (_opPool.Count >= 4096)
				{
					val.Done(new AsyncOpException(6));
				}
				if (!val.IsDone && val.Error == null)
				{
					_opPool.Add(num, val);
				}
				else
				{
					_idPool.Push(num);
				}
				return val;
			}
			catch (Exception ex)
			{
				Debug.LogError(typeof(T).Name + " err ! " + ex.Message + ex.StackTrace);
				return (T)null;
			}
		}

		public T CreateManagedAsyncOpAndExecute<T>(float timeout, params object[] args) where T : AsyncOpBase
		{
			T result = CreateManagedAsyncOp<T>(timeout, args);
			if (result.Error == null)
			{
				result.Execute(args);
			}
			return result;
		}

		public bool HasManagedAsyncOp(ulong id)
		{
			return _opPool.ContainsKey(id);
		}

		public T GetManagedAsyncOp<T>(ulong id) where T : AsyncOpBase
		{
			return _opPool[id] as T;
		}

		public T TryGetManagedAsyncOp<T>(ulong id) where T : AsyncOpBase
		{
			_opPool.TryGetValue(id, out var value);
			return value as T;
		}

		private void Awake()
		{
			_idPool = new AsyncOpIdPool(4096uL);
			_opPool = new Dictionary<ulong, AsyncOpBase>();
			Timing.RunCoroutine(Tick(), GetInstanceID(), "AsyncOpManager.Tick");
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				_idPool = null;
				_opPool.Clear();
				_opPool = null;
				Timing.KillCoroutines(GetInstanceID());
				GC.Collect();
			}
		}

		private IEnumerator<float> Tick()
		{
			while (true)
			{
				IEnumerator<float> enumerator = RefreshManagedPool();
				while (enumerator.MoveNext())
				{
					yield return enumerator.Current;
				}
			}
		}

		private IEnumerator<float> RefreshManagedPool()
		{
			for (ulong id2 = 1uL; id2 <= _idPool.Size; id2++)
			{
				if (id2 % 128 == 0L)
				{
					yield return Timing.WaitForOneFrame;
				}
				AsyncOpBase op = null;
				if (!_opPool.TryGetValue(id2, out op))
				{
					continue;
				}
				if (op.IsDone)
				{
					opsToRemove.Add(op);
					continue;
				}
				op.WarnElapsedTime();
				if (op.HasDeadline && Time.realtimeSinceStartup > op.Deadline)
				{
					op.Done(new AsyncOpException(5));
				}
			}
			for (int i = 0; i < opsToRemove.Count; i++)
			{
				ulong id = opsToRemove[i].Id;
				_idPool.Push(id);
				_opPool[id].Dispose();
				_opPool.Remove(id);
			}
			opsToRemove.Clear();
			yield return Timing.WaitForSeconds(3f);
		}
	}
}
