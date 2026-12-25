using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignMailRow : IDesignRTRow
	{
		private int _type;

		private bool _sticky;

		private int _sender;

		private int _express;

		private int _subject;

		private int _content;

		private int _gift;

		private int _expiredDay;

		private int _id;

		private bool _mbIsAvailable;

		public int Type => _type;

		public bool Sticky => _sticky;

		public int Express => _express;

		public int Subject => _subject;

		public int Content => _content;

		public int ExpiredDay => _expiredDay;

		public int Id => _id;

		public int SenderId => _sender;

		public int GiftBoxId => _gift;

		public R_DesignMailRow(byte[] aryBys, ref int iPos)
		{
			_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sticky = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_sender = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_express = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_subject = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_content = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gift = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_expiredDay = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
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
		}

		public void Dispose()
		{
		}
	}
}
