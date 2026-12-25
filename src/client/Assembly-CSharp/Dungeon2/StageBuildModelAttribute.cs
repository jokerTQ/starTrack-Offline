using System;

namespace Dungeon2
{
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public class StageBuildModelAttribute : Attribute
	{
		public Type BuilderType { get; private set; }

		public StageBuildModelAttribute(Type handler)
		{
			BuilderType = handler;
		}
	}
}
