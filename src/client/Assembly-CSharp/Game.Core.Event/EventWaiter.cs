using System;
using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;

namespace Game.Core.Event
{
	public sealed class EventWaiter<T> : AsyncOpBase where T : EventBase
	{
		private Dictionary<int, T> _expectedEventLookup;

		private HashSet<int> _expectedEvents;

		private HashSet<int> _exceptionalEvents;

		private ExceptionBase _error;

		public EventDispatcher<T> Event { get; set; }

		public Action OnFinished { get; set; }

		public Func<T, ExceptionBase> OnInterrupted { get; set; }

		public override ExceptionBase Error => (base.Error == null) ? _error : base.Error;

		public EventWaiter(ulong id, float timeout)
			: base(id, timeout)
		{
			_error = null;
			Event = null;
			OnFinished = null;
			OnInterrupted = null;
		}

		public override void Dispose()
		{
			if (_expectedEventLookup != null)
			{
				_expectedEventLookup.Clear();
			}
			_expectedEventLookup = null;
			if (_expectedEvents != null)
			{
				_expectedEvents.Clear();
			}
			_expectedEvents = null;
			if (_exceptionalEvents != null)
			{
				_exceptionalEvents.Clear();
			}
			_exceptionalEvents = null;
			_error = null;
			Event = null;
			OnFinished = null;
			OnInterrupted = null;
			base.Dispose();
		}

		~EventWaiter()
		{
			Dispose();
		}

		public void AddEventToWait(int evtType)
		{
			if (_expectedEvents == null)
			{
				_expectedEvents = new HashSet<int>();
			}
			_expectedEvents.Add(evtType);
		}

		public void AddEventToInterrupt(int evtType)
		{
			if (_exceptionalEvents == null)
			{
				_exceptionalEvents = new HashSet<int>();
			}
			_exceptionalEvents.Add(evtType);
		}

		public bool HasEvent(int evtType)
		{
			if (_expectedEventLookup == null)
			{
				return false;
			}
			return _expectedEventLookup.ContainsKey(evtType);
		}

		public T GetEvent(int evtType)
		{
			if (_expectedEventLookup == null)
			{
				return (T)null;
			}
			return _expectedEventLookup[evtType];
		}

		protected override void OnExecute(params object[] args)
		{
			if (Event == null)
			{
				throw new Exception("Event dispatcher hasn't been assigned");
			}
			if (_expectedEventLookup != null)
			{
				_expectedEventLookup.Clear();
			}
			AddEventListeners();
		}

		protected override void OnDone()
		{
			RemoveEventListeners();
		}

		private void AddEventListeners()
		{
			if (_expectedEvents != null && _expectedEvents.Count > 0)
			{
				using (HashSet<int>.Enumerator enumerator = _expectedEvents.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Event.AddNotExistListener(enumerator.Current, OnExpectedEvent);
					}
				}
			}
			if (_exceptionalEvents == null || _exceptionalEvents.Count <= 0)
			{
				return;
			}
			using (HashSet<int>.Enumerator enumerator2 = _exceptionalEvents.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					Event.AddNotExistListener(enumerator2.Current, OnExceptionalEvent);
				}
			}
		}

		private void RemoveEventListeners()
		{
			if (_expectedEvents != null && _expectedEvents.Count > 0)
			{
				using (HashSet<int>.Enumerator enumerator = _expectedEvents.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Event.RemoveExistListener(enumerator.Current, OnExpectedEvent);
					}
				}
			}
			if (_exceptionalEvents == null || _exceptionalEvents.Count <= 0)
			{
				return;
			}
			using (HashSet<int>.Enumerator enumerator2 = _exceptionalEvents.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					Event.RemoveExistListener(enumerator2.Current, OnExceptionalEvent);
				}
			}
		}

		private void OnExpectedEvent(T evt)
		{
			if (_expectedEventLookup == null)
			{
				_expectedEventLookup = new Dictionary<int, T>();
			}
			_expectedEventLookup[evt.EventType] = evt;
			int num = ((_expectedEvents != null) ? _expectedEvents.Count : 0);
			if (_expectedEventLookup.Count == num)
			{
				Done();
				if (OnFinished != null)
				{
					OnFinished();
				}
			}
		}

		private void OnExceptionalEvent(T evt)
		{
			Done();
			if (OnInterrupted != null)
			{
				_error = OnInterrupted(evt);
			}
		}
	}
}
