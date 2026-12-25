using Game.Core.Event;

namespace Game.Player.Dungeon
{
	public class PlayerDungeonEvent : EventBase
	{
		public static readonly PlayerDungeonEvent EMPTY = new PlayerDungeonEvent();

		private object _content;

		public int Code { get; set; }

		public PlayerDungeonEvent(object content = null)
			: this(0, content)
		{
		}

		public PlayerDungeonEvent(int code, object content)
		{
			Code = code;
			SetContent(content);
		}

		public T GetContent<T>()
		{
			try
			{
				return (T)_content;
			}
			catch
			{
				return default(T);
			}
		}

		public void SetContent(object content)
		{
			_content = content;
		}
	}
}
