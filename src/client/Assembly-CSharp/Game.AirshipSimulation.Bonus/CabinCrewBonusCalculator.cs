using System.Collections.Generic;
using Game.AirshipSimulation.Formula;
using Game.Core.Common;
using Game.Design;
using Game.Player.Role;
using TitanUtil;

namespace Game.AirshipSimulation.Bonus
{
	public class CabinCrewBonusCalculator : CabinBonusCalculatorBase
	{
		private float GetCrewBonus(CabinBonusRequest request, R_DesignCrewModRow r)
		{
			float num = 0f;
			int valueIndex = request.ValueIndex;
			if (r.CrewModEnableList[valueIndex])
			{
				Dictionary<string, bool> crewList = request.DataInfo.CrewList;
				using (Dictionary<string, bool>.KeyCollection.Enumerator enumerator = crewList.Keys.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(enumerator.Current);
						num += GetSingleCrewBonus(role, r, valueIndex);
					}
					return num;
				}
			}
			return 0f;
		}

		public override float Calculate(CabinBonusRequest request)
		{
			float num = 0f;
			if (request.DataValue == null)
			{
				Log.Error("this request datavalue is null slot id ={0}", request.DataInfo.SlotID);
				return 0f;
			}
			if (request.DataValue.CrewModID == 0)
			{
				return 0f;
			}
			if (RTDesignUtil.CrewModForm.HasRow(request.DataValue.CrewModID))
			{
				R_DesignCrewModRow row = RTDesignUtil.CrewModForm.GetRow(request.DataValue.CrewModID);
				return GetCrewBonus(request, row);
			}
			Log.Error("the crew mod id {0} is not exist", request.DataValue.CrewModID);
			return 0f;
		}

		public static float GetSingleCrewBonus(RoleData role, R_DesignCrewModRow r, int index)
		{
			if (role == null || !r.CrewModEnableList[index])
			{
				return 0f;
			}
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			num2 = r.ModAltValue[index][0];
			num4 = r.ModAltValue[index][1];
			if (r.ModParaValue[index][0] != 0)
			{
				num = GetRoleParaValue(role, r.ModParaValue[index][0]);
			}
			if (r.ModParaValue[index][1] != 0)
			{
				num3 = GetRoleParaValue(role, r.ModParaValue[index][1]);
			}
			float[] request = new float[4] { num, num2, num3, num4 };
			return CabinFormulaSelector.GetCrewModFormula(r.CrewModifier[index])?.Invoke(request) ?? 0f;
		}

		private static float GetRoleParaValue(RoleData role, int index)
		{
			switch (index)
			{
			case 1:
				return role.level;
			case 2:
				return (float)role.Rank;
			case 3:
				return role.Rarity;
			case 4:
				return role.MaxHp;
			case 5:
				return role.MaxEp;
			case 6:
				return role.Str;
			case 7:
				return role.Def;
			case 8:
				return role.Ats;
			case 9:
				return role.Adf;
			case 10:
				return role.Spd;
			case 11:
				return role.Dex;
			case 12:
				return role.Agl;
			case 13:
				return role.Mov;
			case 14:
				return role.Rng;
			case 15:
				return role.luck;
			case 16:
				return role.GetRoleScore();
			default:
				return 0f;
			}
		}
	}
}
