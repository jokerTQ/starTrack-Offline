namespace Game.Player.Quest
{
	public sealed class QuestNullPendingStepData : QuestPendingStepData
	{
		private static QuestNullPendingStepData _default;

		public static QuestNullPendingStepData Default
		{
			get
			{
				if (_default == null)
				{
					_default = new QuestNullPendingStepData();
				}
				return _default;
			}
		}

		public override bool HasWonBattle(int battleId)
		{
			return false;
		}

		public override int GetKilledMobCount(int mobId)
		{
			return 0;
		}
	}
}
