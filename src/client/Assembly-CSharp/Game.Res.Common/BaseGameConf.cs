using Game.Common;
using Game.Core.Event;
using UnityEngine;

namespace Game.Res.Common
{
	public abstract class BaseGameConf : MonoBehaviour
	{
		private EventDispatcher<GameConfEvent> _dispatcher;

		public EventDispatcher<GameConfEvent> Dispatcher
		{
			get
			{
				if (_dispatcher == null)
				{
					_dispatcher = new EventDispatcher<GameConfEvent>();
				}
				return _dispatcher;
			}
		}

		public abstract void CloneProperties(BaseGameConf setting);

		public void SendUpdate()
		{
			ValidationUtil.ArgumentNotNull(Dispatcher, "this.Dispatcher", $"Checking {GetType().ToString()} Awake() is invoking the base.Awake()");
			Dispatcher.Dispatch(1);
		}

		protected virtual void OnDestroy()
		{
			if (_dispatcher != null)
			{
				_dispatcher.Dispose();
			}
			_dispatcher = null;
		}
	}
}
