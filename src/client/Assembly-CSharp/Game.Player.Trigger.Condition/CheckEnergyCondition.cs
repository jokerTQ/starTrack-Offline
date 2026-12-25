using Game.Core.Common;
using Game.Player.Energy;

namespace Game.Player.Trigger.Condition
{
	public sealed class CheckEnergyCondition : ITriggerCondition
	{
		public CompareFunc Cmp { get; set; }

		public int Val { get; set; }

		public bool Check()
		{
			int energy = SingletonBase<PlayerEnergy>.Instance.GetEnergy(EnergyType.Action);
			return Cmp(energy, Val);
		}

		public int GetConditionId()
		{
			return 4097;
		}
	}
}
