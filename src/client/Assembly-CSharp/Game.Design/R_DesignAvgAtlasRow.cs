using System.Collections.Generic;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignAvgAtlasRow : IDesignRTRow
	{
		private int _charID;

		private BytesString _smile;

		private BytesString _amazing;

		private BytesString _irr;

		private BytesString _serious;

		private BytesString _happy;

		private BytesString _bas;

		private BytesString _spe07;

		private BytesString _spe08;

		private BytesString _spe09;

		private BytesString _spe10;

		private BytesString _spe11;

		private BytesString _spe12;

		private BytesString _spe13;

		private BytesString _spe14;

		private BytesString _spe15;

		private BytesString _spe16;

		private BytesString _spe17;

		private BytesString _spe18;

		private BytesString _spe19;

		private BytesString _spe20;

		private BytesString _spe21;

		private BytesString _spe22;

		private BytesString _spe23;

		private BytesString _spe24;

		private int _id;

		public Dictionary<string, string> AtlasList;

		private bool _mbIsAvailable;

		public int CharID => _charID;

		public string Smile => _smile.ToString();

		public string Amazing => _amazing.ToString();

		public string Irr => _irr.ToString();

		public string Serious => _serious.ToString();

		public string Happy => _happy.ToString();

		public string Bas => _bas.ToString();

		public string Spe07 => _spe07.ToString();

		public string Spe08 => _spe08.ToString();

		public string Spe09 => _spe09.ToString();

		public string Spe10 => _spe10.ToString();

		public string Spe11 => _spe11.ToString();

		public string Spe12 => _spe12.ToString();

		public int Id => _id;

		public R_DesignAvgAtlasRow(byte[] aryBys, ref int iPos)
		{
			_charID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_smile = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_amazing = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_irr = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_serious = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_happy = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_bas = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe07 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe08 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe09 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe10 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe11 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe12 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe13 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe14 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe15 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe16 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe17 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe18 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe19 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe20 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe21 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe22 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe23 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_spe24 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			AtlasList = new Dictionary<string, string>();
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (AtlasList == null)
			{
				AtlasList = new Dictionary<string, string>();
			}
			AtlasList.Clear();
			AtlasList.Add("01smi", _smile.ToString());
			AtlasList.Add("02ama", _amazing.ToString());
			AtlasList.Add("03irr", _irr.ToString());
			AtlasList.Add("04ser", _serious.ToString());
			AtlasList.Add("05hap", _happy.ToString());
			AtlasList.Add("06bas", _bas.ToString());
			AtlasList.Add("07spe", _spe07.ToString());
			AtlasList.Add("08spe", _spe08.ToString());
			AtlasList.Add("09spe", _spe09.ToString());
			AtlasList.Add("10spe", _spe10.ToString());
			AtlasList.Add("11spe", _spe11.ToString());
			AtlasList.Add("12spe", _spe12.ToString());
			AtlasList.Add("13spe", _spe13.ToString());
			AtlasList.Add("14spe", _spe14.ToString());
			AtlasList.Add("15spe", _spe15.ToString());
			AtlasList.Add("16spe", _spe16.ToString());
			AtlasList.Add("17spe", _spe17.ToString());
			AtlasList.Add("18spe", _spe18.ToString());
			AtlasList.Add("19spe", _spe19.ToString());
			AtlasList.Add("20spe", _spe20.ToString());
			AtlasList.Add("21spe", _spe21.ToString());
			AtlasList.Add("22spe", _spe22.ToString());
			AtlasList.Add("23spe", _spe23.ToString());
			AtlasList.Add("24spe", _spe24.ToString());
		}

		public void Dispose()
		{
			if (AtlasList != null)
			{
				AtlasList.Clear();
			}
			AtlasList = null;
			_smile.Dispose();
			_amazing.Dispose();
			_irr.Dispose();
			_serious.Dispose();
			_happy.Dispose();
			_bas.Dispose();
			_spe07.Dispose();
			_spe08.Dispose();
			_spe09.Dispose();
			_spe10.Dispose();
			_spe11.Dispose();
			_spe12.Dispose();
			_spe13.Dispose();
			_spe14.Dispose();
			_spe15.Dispose();
			_spe16.Dispose();
			_spe17.Dispose();
			_spe18.Dispose();
			_spe19.Dispose();
			_spe20.Dispose();
			_spe21.Dispose();
			_spe22.Dispose();
			_spe23.Dispose();
			_spe24.Dispose();
		}
	}
}
