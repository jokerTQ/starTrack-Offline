using Game.Core.Common;

namespace Game.Battle.Skill.Cinematic
{
	public sealed class BscException : ExceptionBase
	{
		public BscException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 1:
				return $"Director of skill '{args[0]}' is gone";
			case 2:
				return $"Failed to initialize director: '{args[0]}'";
			case 3:
				return $"Failed to load skill data '{args[0]}'";
			case 4:
				return $"Failed to load skill anchor '{args[0]}'";
			default:
				return string.Empty;
			}
		}
	}
}
