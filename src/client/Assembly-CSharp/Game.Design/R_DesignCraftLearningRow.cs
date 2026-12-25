using Game.Core.Design;
using Game.Player.Role;

namespace Game.Design
{
	public struct R_DesignCraftLearningRow : IDesignRTRow
	{
		private const int _CONDITION_NUMBER = 3;

		private const int _PARAM_NUMBER = 3;

		private int _group;

		private int _skill;

		private int _condition1;

		private int _cond1Param1;

		private int _cond1Param2;

		private int _cond1Param3;

		private int _condition2;

		private int _cond2Param1;

		private int _cond2Param2;

		private int _cond2Param3;

		private int _condition3;

		private int _cond3Param1;

		private int _cond3Param2;

		private int _cond3Param3;

		private int _id;

		private CraftLearningCond[] _condition;

		private int[,] _param;

		private bool _mbIsAvailable;

		public int Group => _group;

		public int Skill => _skill;

		public int Id => _id;

		public CraftLearningCond[] Condition => _condition;

		public int[,] Param => _param;

		public R_DesignCraftLearningRow(byte[] aryBys, ref int iPos)
		{
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skill = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_condition1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cond1Param1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cond1Param2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cond1Param3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_condition2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cond2Param1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cond2Param2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cond2Param3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_condition3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cond3Param1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cond3Param2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cond3Param3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_condition = null;
			_param = null;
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
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			_condition = new CraftLearningCond[3]
			{
				(CraftLearningCond)_condition1,
				(CraftLearningCond)_condition2,
				(CraftLearningCond)_condition3
			};
			_param = new int[3, 3]
			{
				{ _cond1Param1, _cond1Param2, _cond1Param3 },
				{ _cond2Param1, _cond2Param2, _cond2Param3 },
				{ _cond3Param1, _cond3Param2, _cond3Param3 }
			};
		}

		public void Dispose()
		{
			_condition = null;
			_param = null;
		}
	}
}
