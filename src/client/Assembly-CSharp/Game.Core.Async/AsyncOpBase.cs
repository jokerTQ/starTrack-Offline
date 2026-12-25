using System;
using System.Collections;
using System.Collections.Generic;
using Game.Core.Common;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Core.Async
{
	public abstract class AsyncOpBase : IEnumerator, IDisposable, IEnumerator<float>, IAsyncOpYieldable
	{
		private float _startTime;

		private float _lastTickTime;

		private int _warningCounter;

		private bool _done;

		float IEnumerator<float>.Current
		{
			get
			{
				if (!_done)
				{
					return Timing.WaitForOneFrame;
				}
				return 0f;
			}
		}

		public ulong Id { get; private set; }

		public bool HasTimeout => Timeout > 0f;

		public float Timeout { get; private set; }

		public bool HasDeadline => HasTimeout;

		public float Deadline { get; private set; }

		public float ElapsedTime => Time.realtimeSinceStartup - _startTime;

		public bool IsInited { get; private set; }

		public bool IsExecuted { get; private set; }

		public bool IsDone => !MoveNext();

		public virtual float WarningThreshold { get; set; }

		public virtual ExceptionBase Error => InternalError;

		protected AsyncOpException InternalError { get; private set; }

		public object Current => null;

		public AsyncOpBase(ulong id, float timeout)
		{
			_startTime = 0f;
			_lastTickTime = Time.time;
			_warningCounter = 0;
			_done = false;
			Id = id;
			Timeout = timeout;
			WarningThreshold = 0f;
			IsInited = false;
			IsExecuted = false;
			InternalError = null;
			ResetDeadline();
			AsyncOpManager.instanceCounterPool[GetType().Name].Increase();
		}

		public virtual void Dispose()
		{
		}

		~AsyncOpBase()
		{
			AsyncOpManager.instanceCounterPool[GetType().Name].Decrease();
		}

		public void Init(params object[] args)
		{
			if (IsInited)
			{
				return;
			}
			IsInited = true;
			try
			{
				OnInit(args);
			}
			catch (Exception ex)
			{
				Done(new AsyncOpException(2, ex.ToString()));
			}
		}

		public void Execute(params object[] args)
		{
			if (!_done && !IsExecuted)
			{
				try
				{
					OnExecute(args);
				}
				catch (Exception ex)
				{
					Done(new AsyncOpException(3, ex.ToString()));
				}
				_startTime = Time.realtimeSinceStartup;
				IsExecuted = true;
			}
		}

		public void Done(AsyncOpException error = null)
		{
			if (!_done)
			{
				_done = true;
				InternalError = error;
				try
				{
					OnDone();
				}
				catch (Exception ex)
				{
					InternalError = new AsyncOpException(4, ex.ToString());
				}
				if (Error != null)
				{
					Log.Error("An error detected in async operation '{0}': {1}", this, Error.ToString());
				}
			}
		}

		public void WarnElapsedTime()
		{
			if (!(WarningThreshold <= 0f) && !(ElapsedTime <= WarningThreshold))
			{
				int num = Mathf.FloorToInt(ElapsedTime / WarningThreshold);
				if (_warningCounter < num)
				{
					_warningCounter++;
					Log.Warn("Async operation '{0}' still in executing... (elapsed time: {1:F3}s, warning threshold: {2:F3}s)", this, ElapsedTime, WarningThreshold);
				}
			}
		}

		public void ResetDeadline()
		{
			if (HasTimeout)
			{
				Deadline = Time.realtimeSinceStartup + Timeout;
			}
		}

		protected virtual void OnInit(params object[] args)
		{
		}

		protected virtual void OnExecute(params object[] args)
		{
		}

		protected virtual void OnTick()
		{
		}

		protected virtual void OnDone()
		{
		}

		protected virtual void OnReset()
		{
		}

		public bool MoveNext()
		{
			if (!_done && _lastTickTime != Time.time)
			{
				_lastTickTime = Time.time;
				try
				{
					OnTick();
				}
				catch (Exception ex)
				{
					Done(new AsyncOpException(3, ex.ToString()));
				}
			}
			return !_done;
		}

		public void Reset()
		{
			_startTime = 0f;
			_lastTickTime = Time.time;
			_warningCounter = 0;
			_done = false;
			IsInited = false;
			IsExecuted = false;
			InternalError = null;
			ResetDeadline();
			OnReset();
		}
	}
}
