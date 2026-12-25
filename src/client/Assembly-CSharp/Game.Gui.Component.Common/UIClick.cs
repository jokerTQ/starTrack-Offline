using Game.Core.Event;

namespace Game.Gui.Component.Common
{
	public class UIClick : UIClickBase
	{
		private EventDispatcher<UIClickEvent> _event;

		public EventDispatcher<UIClickEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<UIClickEvent>();
				}
				return _event;
			}
		}

		protected override void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			base.OnDestroy();
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			Event.Dispatch(1, new UIClickEvent(this));
		}

		protected override void OnRightClick(bool isHeavy)
		{
			Event.Dispatch(2, new UIClickEvent(this));
		}

		protected override void OnMiddleClick(bool isHeavy)
		{
			Event.Dispatch(3, new UIClickEvent(this));
		}

		protected override void OnDoubleLeftClick(bool isHeavy)
		{
			Event.Dispatch(4, new UIClickEvent(this));
		}

		protected override void OnDoubleRightClick(bool isHeavy)
		{
			Event.Dispatch(5, new UIClickEvent(this));
		}

		protected override void OnDoubleMiddleClick(bool isHeavy)
		{
			Event.Dispatch(6, new UIClickEvent(this));
		}
	}
}
