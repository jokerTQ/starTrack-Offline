using System.Collections.Generic;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignCabinTechGroupRow : IDesignRTRow
	{
		private int _techID1;

		private int _techID2;

		private int _techID3;

		private int _techID4;

		private int _techID5;

		private int _techID6;

		private int _techID7;

		private int _techID8;

		private int _techID9;

		private int _techID10;

		private int _techID11;

		private int _techID12;

		private int _techID13;

		private int _techID14;

		private int _techID15;

		private int _techID16;

		private int _techID17;

		private int _techID18;

		private int _techID19;

		private int _techID20;

		private int _id;

		public List<int> TechLookUp;

		private bool _mbIsAvailable;

		public int Id => _id;

		public int TechId1 => _techID1;

		public int TechId2 => _techID2;

		public int TechId3 => _techID3;

		public int TechId4 => _techID4;

		public int TechId5 => _techID5;

		public int TechId6 => _techID6;

		public int TechId7 => _techID7;

		public int TechId8 => _techID8;

		public int TechId9 => _techID9;

		public int TechId10 => _techID10;

		public int TechId11 => _techID11;

		public int TechId12 => _techID12;

		public int TechId13 => _techID13;

		public int TechId14 => _techID14;

		public int TechId15 => _techID15;

		public int TechId16 => _techID16;

		public int TechId17 => _techID17;

		public int TechId18 => _techID18;

		public int TechId19 => _techID19;

		public int TechId20 => _techID20;

		public R_DesignCabinTechGroupRow(byte[] aryBys, ref int iPos)
		{
			_techID1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID4 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID5 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID6 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID7 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID8 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID9 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID10 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID11 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID12 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID13 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID14 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID15 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID16 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID17 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID18 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID19 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_techID20 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			TechLookUp = new List<int>();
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
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (TechLookUp == null)
			{
				TechLookUp = new List<int>();
			}
			TechLookUp.Add(TechId1);
			TechLookUp.Add(TechId2);
			TechLookUp.Add(TechId3);
			TechLookUp.Add(TechId4);
			TechLookUp.Add(TechId5);
			TechLookUp.Add(TechId6);
			TechLookUp.Add(TechId7);
			TechLookUp.Add(TechId8);
			TechLookUp.Add(TechId9);
			TechLookUp.Add(TechId10);
			TechLookUp.Add(TechId11);
			TechLookUp.Add(TechId12);
			TechLookUp.Add(TechId13);
			TechLookUp.Add(TechId14);
			TechLookUp.Add(TechId15);
			TechLookUp.Add(TechId16);
			TechLookUp.Add(TechId17);
			TechLookUp.Add(TechId18);
			TechLookUp.Add(TechId19);
			TechLookUp.Add(TechId20);
		}

		public void Dispose()
		{
			if (TechLookUp != null && TechLookUp.Count > 0)
			{
				TechLookUp.Clear();
			}
			TechLookUp = null;
		}
	}
}
