using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignBooktabsRow : IDesignRTRow
	{
		private int _maintitle;

		private int _titlelevel;

		private int _group;

		private int _order;

		private int _belong;

		private int _text;

		private int _case;

		private int _param;

		private int _param1;

		private float _param2;

		private int _id;

		private bool _mbIsAvailable;

		public int Maintitle => _maintitle;

		public int Titlelevel => _titlelevel;

		public int Group => _group;

		public int Order => _order;

		public int Belong => _belong;

		public int Text => _text;

		public int Case => _case;

		public int Param => _param;

		public int Param1 => _param1;

		public float Param2 => _param2;

		public int Id => _id;

		public R_DesignBooktabsRow(byte[] aryBys, ref int iPos)
		{
			_maintitle = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_titlelevel = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_order = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_belong = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_text = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_case = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_param = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_param1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_param2 = DesignUtil.PosRead_Single(aryBys, ref iPos);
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
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
		}

		public void Dispose()
		{
		}
	}
}
