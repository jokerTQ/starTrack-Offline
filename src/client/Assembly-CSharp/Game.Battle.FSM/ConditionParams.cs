namespace Game.Battle.FSM
{
	public class ConditionParams
	{
		public bool IsGameStart;

		public bool IsStartSkill;

		public bool IsTurnStart;

		public bool IsJudge;

		public bool IsPlayer;

		public bool IsAI;

		public bool IsSBreak;

		public bool IsArtCast;

		public bool IsJointBatWatch;

		public bool IsJointBatAction;

		public bool IsSBreakUI;

		public bool IsAttackBtn;

		public bool IsCraftBtn;

		public bool IsItemBtn;

		public bool IsFleeBtn;

		public bool IsStandbyBtn;

		public bool IsMoveBtn;

		public bool IsArtBtn;

		public bool IsChangeBtn;

		public bool IsWatchBtn;

		public bool IsUISelect;

		public bool IsCancel;

		public bool IsPerformEnd;

		public bool IsPerform;

		public bool IsWin;

		public bool IsLose;

		public void BtnRest()
		{
			IsAttackBtn = false;
			IsCraftBtn = false;
			IsItemBtn = false;
			IsFleeBtn = false;
			IsStandbyBtn = false;
			IsMoveBtn = false;
			IsArtBtn = false;
			IsChangeBtn = false;
			IsWatchBtn = false;
		}
	}
}
