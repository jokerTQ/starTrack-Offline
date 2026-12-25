using Game.Core.Util;

namespace Game.Common.Checker
{
	public abstract class CheckerHandler
	{
		public abstract int Type { get; }

		public bool Execute(CheckerArgs args)
		{
			if (BitwiseFlagHelper.HasFlag((int)args.CheckType, Type))
			{
				return OnExecute(args);
			}
			return true;
		}

		protected abstract bool OnExecute(CheckerArgs args);
	}
}
