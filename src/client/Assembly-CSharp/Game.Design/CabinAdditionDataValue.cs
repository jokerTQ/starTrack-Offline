using System;

namespace Game.Design
{
	public class CabinAdditionDataValue : IDisposable
	{
		public int[] Values = new int[3];

		public int CrewModID;

		public int AdditionType;

		public string DescText;

		public int GroupId;

		public int Limit;

		public void Dispose()
		{
			Values = null;
		}
	}
}
