namespace Game.AirshipSimulation.Formula
{
	public static class CabinFormulaSelector
	{
		public delegate T ModFormulaDelegate<T>(T[] request);

		public static ModFormulaDelegate<float> GetTechModFormula(int formulaType)
		{
			switch (formulaType)
			{
			case 1:
				return CabinTechModFormula1;
			case 2:
				return CabinTechModFormula2;
			case 3:
				return CabinTechModFormula3;
			default:
				return EmptyModFormula;
			}
		}

		public static ModFormulaDelegate<float> GetCrewModFormula(int formulaType)
		{
			switch (formulaType)
			{
			case 1:
				return CabinCrewModFormula1;
			case 2:
				return CabinCrewModFormula2;
			case 3:
				return CabinCrewModFormula3;
			default:
				return EmptyModFormula;
			}
		}

		public static ModFormulaDelegate<int> GetFinalModFormula(int formulaType)
		{
			switch (formulaType)
			{
			case 1:
				return CabinAddCrewMaxModFormula;
			case 2:
				return CabinAddItemStorageModFormula;
			case 3:
				return CabinRemainsStorageModFormula;
			case 4:
				return CabinDungeonBackpackModFormula;
			case 7:
				return CabinProductionModFormula;
			case 5:
				return CabinMoraleModFormula;
			case 6:
				return CabinCampModFormula;
			case 10:
				return CabinExpeditionLevelModFormula;
			case 9:
				return CabinExpeditionLuckModFormula;
			case 11:
				return CabinExpeditionSuccessModFormula;
			case 8:
				return CabinExSkillModFormula;
			case 12:
				return RepiceModFormula;
			case 13:
				return ProductionTimeDownModFormula;
			case 14:
				return BattleExpModFormula;
			case 15:
				return SepitModFormula;
			case 16:
				return CollectionModFormula;
			default:
				return EmptyModFormula;
			}
		}

		private static int BattleExpModFormula(int[] request)
		{
			int num = 0;
			return num + request[1];
		}

		private static int CabinAddCrewMaxModFormula(int[] request)
		{
			int num = 0;
			return num + request[0];
		}

		private static int CabinAddItemStorageModFormula(int[] request)
		{
			int num = 0;
			return num + request[0];
		}

		private static int CabinCampModFormula(int[] request)
		{
			int num = 0;
			return num + request[0];
		}

		private static float CabinCrewModFormula1(float[] request)
		{
			float num = 0f;
			return num + request[0] / request[1];
		}

		private static float CabinCrewModFormula2(float[] request)
		{
			float num = 0f;
			return num + (request[0] / request[1] + request[2] / request[3]);
		}

		private static float CabinCrewModFormula3(float[] request)
		{
			float num = 0f;
			return num + request[0] / 100f * request[1];
		}

		private static int CabinDungeonBackpackModFormula(int[] request)
		{
			int num = 0;
			return num + request[0];
		}

		private static int CabinExSkillModFormula(int[] request)
		{
			return 0;
		}

		private static int CabinExpeditionLevelModFormula(int[] request)
		{
			int num = 0;
			return num + request[0];
		}

		private static int CabinExpeditionLuckModFormula(int[] request)
		{
			int num = 0;
			return num + request[0];
		}

		private static int CabinExpeditionSuccessModFormula(int[] request)
		{
			int num = 0;
			return num + request[0];
		}

		private static int CabinMoraleModFormula(int[] request)
		{
			int num = 0;
			return num + request[0];
		}

		private static int CabinProductionModFormula(int[] request)
		{
			int num = 0;
			return num + request[0];
		}

		private static int CabinRemainsStorageModFormula(int[] request)
		{
			int num = 0;
			return num + request[0];
		}

		private static float CabinTechModFormula1(float[] request)
		{
			float num = 0f;
			return num + (request[0] + request[1]);
		}

		private static float CabinTechModFormula2(float[] request)
		{
			float num = 0f;
			return num + request[0] * request[1];
		}

		private static float CabinTechModFormula3(float[] request)
		{
			float num = 0f;
			return request[1];
		}

		private static int CollectionModFormula(int[] request)
		{
			int num = 0;
			return num + request[0];
		}

		private static int EmptyModFormula(int[] request)
		{
			return 0;
		}

		private static float EmptyModFormula(float[] request)
		{
			return 0f;
		}

		private static int ProductionTimeDownModFormula(int[] request)
		{
			int num = 0;
			return num + request[0];
		}

		private static int RepiceModFormula(int[] request)
		{
			int num = 0;
			return num + request[0];
		}

		private static int SepitModFormula(int[] request)
		{
			int num = 0;
			return num + request[1];
		}
	}
}
