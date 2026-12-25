using System.Collections.Generic;
using Game.AirshipSimulation.Formula;
using Game.Design;
using TitanUtil;

namespace Game.AirshipSimulation.Bonus
{
	public class CabinTechBonusCalculator : CabinBonusCalculatorBase
	{
		public float GetTechModValue(CabinBonusRequest request)
		{
			float num = 0f;
			Dictionary<int, bool> unLockTechList = request.DataInfo.UnLockTechList;
			if (unLockTechList.Count > 0)
			{
				using (Dictionary<int, bool>.KeyCollection.Enumerator enumerator = unLockTechList.Keys.GetEnumerator())
				{
					int num2 = 0;
					while (enumerator.MoveNext())
					{
						num2 = enumerator.Current;
						if (!RTDesignUtil.CabinTechForm.HasRow(num2))
						{
							continue;
						}
						R_DesignCabinTechRow row = RTDesignUtil.CabinTechForm.GetRow(num2);
						if (row.TechAdditionType == request.DataValue.AdditionType)
						{
							float[] request2 = new float[2]
							{
								num,
								row.TechModValue[request.ValueIndex]
							};
							CabinFormulaSelector.ModFormulaDelegate<float> techModFormula = CabinFormulaSelector.GetTechModFormula(row.TechMethValue[request.ValueIndex]);
							if (techModFormula != null)
							{
								num = techModFormula(request2);
							}
						}
					}
				}
			}
			return num;
		}

		public override float Calculate(CabinBonusRequest request)
		{
			float num = 0f;
			if (request.DataValue == null)
			{
				Log.Error("this request datavalue is null slot id ={0}", request.DataInfo.SlotID);
				return 0f;
			}
			return GetTechModValue(request);
		}
	}
}
