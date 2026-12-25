namespace Game.AirshipSimulation.Bonus
{
	public abstract class CabinBonusCalculatorBase
	{
		public CabinBonusCalculatorBase()
		{
		}

		public abstract float Calculate(CabinBonusRequest dataValue);
	}
}
