using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignQuestGuideRow : IDesignRTRow
	{
		private int _questID;

		private int _formType;

		private int _eventID;

		private int _questStep;

		private int _action;

		private int _id;

		private bool _mbIsAvailable;

		public int QuestID => _questID;

		public int FormType => _formType;

		public int EventID => _eventID;

		public int QuestStep => _questStep;

		public int Action => _action;

		public int Id => _id;

		public R_DesignQuestGuideRow(byte[] aryBys, ref int iPos)
		{
			_questID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_formType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_eventID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_questStep = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_action = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
