using System;
using Game.Core.Event;

namespace Game.Tool.Battle
{
	public static class EditorEventer
	{
		private static EventDispatcher<EditorEvent> _dispatcher;

		private static EventDispatcher<EditorEvent> Dispatcher
		{
			get
			{
				if (_dispatcher == null)
				{
					_dispatcher = new EventDispatcher<EditorEvent>();
				}
				return _dispatcher;
			}
		}

		public static void ClearStaticRef()
		{
			_dispatcher = null;
		}

		public static void AddNotExistListener(int event_type, Action<EditorEvent> cb)
		{
			Dispatcher.AddNotExistListener(event_type, cb);
		}

		public static void RemoveExistListener(int event_type, Action<EditorEvent> cb)
		{
			Dispatcher.RemoveExistListener(event_type, cb);
		}

		public static bool HasListener(int event_type, Action<EditorEvent> cb)
		{
			return Dispatcher.HasListener(event_type, cb);
		}

		public static void Dispatch(EditorEvent evt)
		{
			Dispatcher.Dispatch(evt.Type, evt);
		}

		public static void ClearListeners()
		{
			Dispatcher.ClearListeners();
		}
	}
}
