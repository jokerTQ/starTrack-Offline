using System;

namespace Game.Player.Dungeon
{
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public class DungeonRpcHandleAttribute : System.Attribute
	{
		public Type HandlerType { get; private set; }

		public DungeonRpcHandleAttribute(Type handler)
		{
			HandlerType = handler;
		}
	}
}
