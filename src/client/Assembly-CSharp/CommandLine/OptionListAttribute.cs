using System;
using System.Diagnostics.CodeAnalysis;

namespace CommandLine
{
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public sealed class OptionListAttribute : BaseOptionAttribute
	{
		private const char DefaultSeparator = ':';

		[SuppressMessage("Microsoft.Design", "CA1019:DefineAccessorsForAttributeArguments", Justification = "The char Separator property matches shortName char constructor argument because the ShortName property is defined in BaseOptionAttribute as nullable char")]
		public char Separator { get; set; }

		public OptionListAttribute()
		{
			base.AutoLongName = true;
			Separator = ':';
		}

		public OptionListAttribute(char shortName)
			: base(shortName, null)
		{
		}

		public OptionListAttribute(string longName)
			: base(null, longName)
		{
		}

		public OptionListAttribute(char shortName, string longName)
			: base(shortName, longName)
		{
			Separator = ':';
		}

		public OptionListAttribute(char shortName, string longName, char separator)
			: base(shortName, longName)
		{
			Separator = separator;
		}
	}
}
