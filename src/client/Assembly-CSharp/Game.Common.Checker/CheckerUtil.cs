using System.Collections.Generic;

namespace Game.Common.Checker
{
	public class CheckerUtil
	{
		private static List<CheckerHandler> _pool;

		private static List<CheckerHandler> Pool
		{
			get
			{
				if (_pool == null)
				{
					_pool = new List<CheckerHandler>();
					Init();
				}
				return _pool;
			}
		}

		private static void Init()
		{
			Pool.Add(new RoleChecker());
			Pool.Add(new BackpackChecker());
			Pool.Add(new EnergyChecker());
			Pool.Add(new ItemChecker());
			Pool.Add(new MailChecker());
		}

		public static bool Check(CheckerArgs args)
		{
			for (int i = 0; i < Pool.Count; i++)
			{
				if (!Pool[i].Execute(args))
				{
					return false;
				}
			}
			return true;
		}
	}
}
