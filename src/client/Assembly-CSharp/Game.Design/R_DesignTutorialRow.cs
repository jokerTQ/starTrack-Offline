using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignTutorialRow : IDesignRTRow
	{
		private int _tab;

		private int _title;

		private int _content;

		private int _picture;

		private BytesString _url;

		private int _sort;

		private int _type;

		private int _arg1;

		private int _arg2;

		private BytesString _arg3;

		private int _show;

		private int _id;

		private bool _mbIsAvailable;

		public int Tab => _tab;

		public int Title => _title;

		public int Content => _content;

		public int Picture => _picture;

		public string Url => _url.ToString();

		public int Sort => _sort;

		public int Type => _type;

		public int Arg1 => _arg1;

		public int Arg2 => _arg2;

		public string Arg3 => _arg3.ToString();

		public int Id => _id;

		public bool Show => _show == 1;

		public R_DesignTutorialRow(byte[] aryBys, ref int iPos)
		{
			_tab = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_title = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_content = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_picture = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_url = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_sort = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_arg1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_arg2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_arg3 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_show = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
		}

		public void Dispose()
		{
			_url.Dispose();
			_arg3.Dispose();
		}
	}
}
