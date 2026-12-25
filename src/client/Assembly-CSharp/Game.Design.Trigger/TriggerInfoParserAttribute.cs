using System;

namespace Game.Design.Trigger
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class TriggerInfoParserAttribute : Attribute
	{
		public Type ParserType { get; private set; }

		public TriggerInfoParserAttribute(Type type)
		{
			ParserType = type;
		}
	}
}
