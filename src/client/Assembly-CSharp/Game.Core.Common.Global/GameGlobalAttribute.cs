using System;

namespace Game.Core.Common.Global
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class GameGlobalAttribute : Attribute
	{
		public System.Type ComponentType { get; private set; }

		public GameGlobalAttribute(System.Type componentType)
		{
			ComponentType = componentType;
		}
	}
}
