using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignWorldEventRow : IDesignRTRow
	{
		private int _mapID;

		private int _actionTime;

		private int _storyPoint;

		private int _storyName;

		private int _storyIcon;

		private int _questID;

		private int _stepNpcEnabled;

		private int _stepNpcClosed;

		private int _id;

		public string StoryNameString;

		private bool _mbIsAvailable;

		public int MapID => _mapID;

		public int ActionTime => _actionTime;

		public int StoryPoint => _storyPoint;

		public int StoryName => _storyName;

		public int StoryIcon => _storyIcon;

		public int QuestID => _questID;

		public int Id => _id;

		public int StepEnabled => _stepNpcEnabled;

		public int StepClosed => _stepNpcClosed;

		public R_DesignWorldEventRow(byte[] aryBys, ref int iPos)
		{
			_mapID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_actionTime = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_storyPoint = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_storyName = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_storyIcon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_questID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_stepNpcEnabled = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_stepNpcClosed = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			StoryNameString = string.Empty;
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
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			StoryNameString = RTDesignUtil.TextForm.GetText(StoryName);
		}

		public void Dispose()
		{
			StoryNameString = null;
		}
	}
}
