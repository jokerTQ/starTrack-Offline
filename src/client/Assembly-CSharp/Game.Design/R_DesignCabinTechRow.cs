using System.Collections.Generic;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignCabinTechRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__TECHMETH = 3;

		private const byte C_FIELD_LEN__TECHMOD = 3;

		private int _techNameID;

		private int _techRank;

		private int _techIcon;

		private int _techPrice;

		private int _techDescription;

		private int _techAdditionType;

		private int[] _techMeth;

		private int[] _techMod;

		private int _techRecipe;

		private int _id;

		public string TechNameString;

		public List<int> TechModValue;

		public List<int> TechMethValue;

		private bool _mbIsAvailable;

		public int TechNameID => _techNameID;

		public int TechRank => _techRank;

		public int TechIcon => _techIcon;

		public int TechPrice => _techPrice;

		public int TechDescription => _techDescription;

		public int TechAdditionType => _techAdditionType;

		public int TechRecipe => _techRecipe;

		public int Id => _id;

		public R_DesignCabinTechRow(byte[] aryBys, ref int iPos)
		{
			_techNameID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techRank = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techIcon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techPrice = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techDescription = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techAdditionType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techMeth = new int[3];
			for (int i = 0; i < _techMeth.Length; i++)
			{
				_techMeth[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_techMod = new int[3];
			for (int j = 0; j < _techMod.Length; j++)
			{
				_techMod[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_techRecipe = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			TechNameString = string.Empty;
			TechModValue = new List<int>();
			TechMethValue = new List<int>();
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
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 3; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 3; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (TechModValue == null)
			{
				TechModValue = new List<int>();
			}
			if (TechMethValue == null)
			{
				TechMethValue = new List<int>();
			}
			for (int i = 0; i < 3; i++)
			{
				TechModValue.Add(_techMod[i]);
				TechMethValue.Add(_techMeth[i]);
			}
		}

		public void Dispose()
		{
			_techMeth = null;
			_techMod = null;
			if (TechModValue != null && TechModValue.Count > 0)
			{
				TechModValue.Clear();
			}
			TechModValue = null;
			if (TechMethValue != null && TechMethValue.Count > 0)
			{
				TechMethValue.Clear();
			}
			TechMethValue = null;
		}
	}
}
