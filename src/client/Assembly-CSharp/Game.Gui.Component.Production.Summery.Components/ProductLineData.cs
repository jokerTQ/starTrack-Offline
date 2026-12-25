using System.Collections.Generic;
using Game.AirshipSimulation;

namespace Game.Gui.Component.Production.Summery.Components
{
	public class ProductLineData
	{
		public CabinDataInfo cabinDataInfo;

		public int productIndex;

		public List<int> GetProductLinePara()
		{
			if (cabinDataInfo.ProduceLine != null && cabinDataInfo.ProduceLine.ContainsKey(productIndex))
			{
				return cabinDataInfo.ProduceLine[productIndex];
			}
			return null;
		}
	}
}
