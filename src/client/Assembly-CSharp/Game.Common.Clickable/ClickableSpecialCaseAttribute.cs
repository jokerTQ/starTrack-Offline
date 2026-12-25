using System;

namespace Game.Common.Clickable
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class ClickableSpecialCaseAttribute : Attribute
	{
		public int ButtonId { get; private set; }

		public Type Class { get; private set; }

		public ClickableSpecialCaseAttribute(int buttonId, Type specialCaseClass)
		{
			ButtonId = buttonId;
			Class = specialCaseClass;
		}
	}
}
