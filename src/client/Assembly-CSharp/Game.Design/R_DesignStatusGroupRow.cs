using Game.Core.Design;
using Game.Player.Status;

namespace Game.Design
{
	public struct R_DesignStatusGroupRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__GROUPPARAMS = 3;

		private int _group;

		private int _groupSubset;

		private int[] _groupParams;

		private int _statusContext;

		private StatusCase _statusCase;

		private int _statusId;

		private int _id;

		public StatusGroupCriterion GroupCriterion;

		private bool _mbIsAvailable;

		public int Group => _group;

		public int Id => _id;

		public R_DesignStatusGroupRow(byte[] aryBys, ref int iPos)
		{
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_groupSubset = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_groupParams = new int[3];
			for (int i = 0; i < _groupParams.Length; i++)
			{
				_groupParams[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_statusContext = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_statusCase = (StatusCase)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_statusId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			GroupCriterion = null;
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
			for (int i = 0; i < 3; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			GroupCriterion = new StatusGroupCriterion(_groupSubset, _statusContext, _statusCase, _statusId, _groupParams);
		}

		public void Dispose()
		{
			_groupParams = null;
			if (GroupCriterion != null)
			{
				GroupCriterion.Dispose();
			}
			GroupCriterion = null;
		}
	}
}
