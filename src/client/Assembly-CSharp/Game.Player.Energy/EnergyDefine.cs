using Game.Design;

namespace Game.Player.Energy
{
	public static class EnergyDefine
	{
		public static int GetEnergyCapMax(EnergyType eType)
		{
			return GetEnergyCapMax((int)eType);
		}

		public static int GetEnergyCapMax(int energyId)
		{
			return RTDesignUtil.EnergyForm.HasRow(energyId) ? RTDesignUtil.EnergyForm.GetRow(energyId).EnergyCapMax : 0;
		}

		public static bool GetEnergyCapExceedable(EnergyType eType)
		{
			return GetEnergyCapExceedable((int)eType);
		}

		public static bool GetEnergyCapExceedable(int energyId)
		{
			return RTDesignUtil.EnergyForm.HasRow(energyId) && RTDesignUtil.EnergyForm.GetRow(energyId).EnergyCapExceedable;
		}

		public static int GetEnergyAutofillType(EnergyType eType)
		{
			return GetEnergyAutofillType((int)eType);
		}

		public static int GetEnergyAutofillType(int energyId)
		{
			return RTDesignUtil.EnergyForm.HasRow(energyId) ? RTDesignUtil.EnergyForm.GetRow(energyId).EnergyAutoFillType : 0;
		}

		public static int GetEnergyAutofillFirstParam(EnergyType eType)
		{
			return GetEnergyAutofillFirstParam((int)eType);
		}

		public static int GetEnergyAutofillFirstParam(int energyId)
		{
			return RTDesignUtil.EnergyForm.HasRow(energyId) ? RTDesignUtil.EnergyForm.GetRow(energyId).GetFirstParam() : 0;
		}
	}
}
