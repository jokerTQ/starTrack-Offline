using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignTutorRow : IDesignRTRow
	{
		private int _lv;

		private int _gTuror;

		private int _gCruit;

		private int _id;

		public int GTutor;

		public int GRecruit;

		private bool _mbIsAvailable;

		public int Id => _id;

		public int LV => _lv;

		public R_DesignTutorRow(byte[] aryBys, ref int iPos)
		{
			_lv = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gTuror = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gCruit = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			GTutor = 0;
			GRecruit = 0;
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
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			R_DesignMailRow row = RTDesignUtil.MailForm.GetRow(_gTuror);
			if (row.IsAvailable())
			{
				GTutor = row.GiftBoxId;
				R_DesignMailRow row2 = RTDesignUtil.MailForm.GetRow(_gCruit);
				if (row2.IsAvailable())
				{
					GRecruit = row2.GiftBoxId;
				}
			}
		}

		public void Dispose()
		{
		}
	}
}
