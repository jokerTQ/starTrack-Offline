using System.Collections.Generic;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignChallengeRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__IDLIST = 4;

		private const byte C_FIELD_LEN__COUNTLIST = 4;

		private int _rewardType;

		private int _lower;

		private int _upper;

		private int[] _idList;

		private int[] _countList;

		private int _id;

		private ChallengeRewardBlock _crBlock;

		private bool _mbIsAvailable;

		public int RewardType => _rewardType;

		public int Id => _id;

		public ChallengeRewardBlock CRBlock => _crBlock;

		public R_DesignChallengeRow(byte[] aryBys, ref int iPos)
		{
			_rewardType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_lower = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_upper = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_idList = new int[4];
			for (int i = 0; i < _idList.Length; i++)
			{
				_idList[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_countList = new int[4];
			for (int j = 0; j < _countList.Length; j++)
			{
				_countList[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_crBlock = null;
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
			for (int i = 0; i < 4; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 4; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			_crBlock = new ChallengeRewardBlock();
			_crBlock.LowerLimit = _lower;
			_crBlock.UpperLimit = _upper;
			_crBlock.Rewards = new List<ChallengeRewardItem>();
			for (int i = 0; i < _idList.Length; i++)
			{
				_crBlock.Rewards.Add(new ChallengeRewardItem
				{
					id = _idList[i],
					count = _countList[i]
				});
			}
		}

		public void Dispose()
		{
			_idList = null;
			_countList = null;
			if (_crBlock != null)
			{
				_crBlock.Dispose();
			}
			_crBlock = null;
		}
	}
}
