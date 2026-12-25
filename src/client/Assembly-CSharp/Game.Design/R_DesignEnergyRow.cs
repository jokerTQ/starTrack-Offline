using System;
using System.Collections.Generic;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignEnergyRow : IDesignRTRow
	{
		private int _energyDefault;

		private int _energyCapDefault;

		private int _energyCapMax;

		private bool _energyCapExceedable;

		private BytesString _energyAutoFillStartTime;

		private int _energyAutoFillTimezone;

		private int _energyAutoFillType;

		private BytesString _energyAutoFillParam;

		private int _energyAutoFillAmount;

		private int _id;

		public List<int> IntParam;

		private bool _mbIsAvailable;

		public int EnergyDefault => _energyDefault;

		public int EnergyCapDefault => _energyCapDefault;

		public int EnergyCapMax => _energyCapMax;

		public bool EnergyCapExceedable => _energyCapExceedable;

		public int EnergyAutoFillTimezone => _energyAutoFillTimezone;

		public int EnergyAutoFillType => _energyAutoFillType;

		public string EnergyAutoFillParam => _energyAutoFillParam.ToString();

		public int EnergyAutoFillAmount => _energyAutoFillAmount;

		public int Id => _id;

		public R_DesignEnergyRow(byte[] aryBys, ref int iPos)
		{
			_energyDefault = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_energyCapDefault = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_energyCapMax = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_energyCapExceedable = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_energyAutoFillStartTime = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_energyAutoFillTimezone = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_energyAutoFillType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_energyAutoFillParam = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_energyAutoFillAmount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			IntParam = null;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			string[] array = EnergyAutoFillParam.Split(',');
			int result = -1;
			IntParam = new List<int>();
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out result))
				{
					IntParam.Add(result);
					continue;
				}
				throw new Exception($"能量ID: {Id} EnergyAutoFillParam 應為整數 目前為:{EnergyAutoFillParam}");
			}
			if (EnergyAutoFillType == 0 && IntParam.Count != 1)
			{
				throw new Exception(string.Format("能量ID:{0} 回復規則為:{1}時 參數需為1個整數)", Id, 0, EnergyAutoFillParam));
			}
		}

		public void Dispose()
		{
		}

		public int GetFirstParam()
		{
			return (IntParam != null && IntParam.Count > 0) ? IntParam[0] : 0;
		}
	}
}
