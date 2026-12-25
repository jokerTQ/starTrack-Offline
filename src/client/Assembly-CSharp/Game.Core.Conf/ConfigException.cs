using Game.Core.Common;

namespace Game.Core.Conf
{
	public sealed class ConfigException : ExceptionBase
	{
		public ConfigException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 1:
				return string.Format("Config '{0}' not found", args);
			case 2:
				return string.Format("Failed to load config '{0}': {1}", args);
			case 3:
				return "ConfigInitiator missing all config objects!";
			default:
				return string.Empty;
			}
		}
	}
}
