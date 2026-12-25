using System;

namespace TitanConsole
{
	public class ConsoleCommand
	{
		public string helpText;

		public Func<string, string> method;

		public string description;

		public ConsoleCommand(string description, Func<string, string> method, string helpText)
		{
			this.description = description;
			this.method = method;
			this.helpText = helpText;
		}
	}
}
