using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignAchievementRow : IDesignRTRow
	{
		private int _achvType;

		private int _achvNameBefore;

		private int _achvNameAfter;

		private int _achvDescBefore;

		private int _achvDescAfter;

		private int _achvParent;

		private int _achvExpire;

		private int _achvPreceding;

		private int _achvNotification;

		private int _achvTrigger;

		private int _rewardPoint;

		private int _rewardType;

		private int _rewardID;

		private int _rewardAmount;

		private int _checkCount;

		private int _shareable;

		private int _id;

		private bool _mbIsAvailable;

		public int AchvType => _achvType;

		public int AchvNameBefore => _achvNameBefore;

		public int AchvNameAfter => _achvNameAfter;

		public int AchvDescBefore => _achvDescBefore;

		public int AchvDescAfter => _achvDescAfter;

		public int AchvParent => _achvParent;

		public int AchvExpire => _achvExpire;

		public int AchvPreceding => _achvPreceding;

		public int AchvNotification => _achvNotification;

		public int AchvTrigger => _achvTrigger;

		public int RewardPoint => _rewardPoint;

		public int RewardType => _rewardType;

		public int RewardID => _rewardID;

		public int RewardAmount => _rewardAmount;

		public int CheckCount => _checkCount;

		public int Shareable => _shareable;

		public int Id => _id;

		public R_DesignAchievementRow(byte[] aryBys, ref int iPos)
		{
			_achvType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_achvNameBefore = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_achvNameAfter = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_achvDescBefore = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_achvDescAfter = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_achvParent = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_achvExpire = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_achvPreceding = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_achvNotification = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_achvTrigger = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rewardPoint = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rewardType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rewardID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rewardAmount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_checkCount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_shareable = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
		}

		public void Dispose()
		{
		}
	}
}
