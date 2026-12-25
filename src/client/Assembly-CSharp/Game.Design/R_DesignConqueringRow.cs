using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignConqueringRow : IDesignRTRow
	{
		private int _contentType;

		private int _stageID;

		private int _wave;

		private int _stageIcon;

		private int _rewardBoxCloseIcon;

		private int _rewardBoxOpenIcon;

		private int _mobType;

		private int _id;

		private bool _mbIsAvailable;

		public int ContentType => _contentType;

		public int StageID => _stageID;

		public int Wave => _wave;

		public int StageIcon => _stageIcon;

		public int RewardBoxCloseIcon => _rewardBoxCloseIcon;

		public int RewardBoxOpenIcon => _rewardBoxOpenIcon;

		public int MobType => _mobType;

		public int Id => _id;

		public R_DesignConqueringRow(byte[] aryBys, ref int iPos)
		{
			_contentType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_stageID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_wave = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_stageIcon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rewardBoxCloseIcon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rewardBoxOpenIcon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mobType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (ContentType == 1)
			{
			}
		}

		public void Dispose()
		{
		}
	}
}
