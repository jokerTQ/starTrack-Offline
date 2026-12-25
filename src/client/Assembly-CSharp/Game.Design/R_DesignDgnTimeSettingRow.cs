using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignDgnTimeSettingRow : IDesignRTRow
	{
		private bool _showUI;

		private int _needToConfirm;

		private int _confirmMsgId;

		private int _tweenAlertTime;

		private bool _reverseMoralMmeter;

		private int _id;

		private bool _mbIsAvailable;

		public bool ShowUI => _showUI;

		public int NeedToConfirm => _needToConfirm;

		public int ConfirmMsgId => _confirmMsgId;

		public int TweenAlertTime => _tweenAlertTime;

		public bool ReverseMoralMmeter => _reverseMoralMmeter;

		public int Id => _id;

		public R_DesignDgnTimeSettingRow(byte[] aryBys, ref int iPos)
		{
			_showUI = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_needToConfirm = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_confirmMsgId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_tweenAlertTime = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_reverseMoralMmeter = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void Dispose()
		{
		}

		public void OnParsed()
		{
		}
	}
}
