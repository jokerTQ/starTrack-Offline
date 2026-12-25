using Game.Core.Common;
using Game.Player.Energy;

namespace Game.Common.Checker
{
	public class EnergyChecker : CheckerHandler
	{
		public override int Type => 1;

		protected override bool OnExecute(CheckerArgs args)
		{
			int energy = SingletonBase<PlayerEnergy>.Instance.GetEnergy(args.EnergyType);
			if (energy < args.EnergyPoint)
			{
				if (args.ShowMsg)
				{
					CommonUtil.ShowApNotEnoughMsg();
				}
				return false;
			}
			return true;
		}
	}
}
