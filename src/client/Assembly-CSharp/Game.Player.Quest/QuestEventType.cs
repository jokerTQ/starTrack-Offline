namespace Game.Player.Quest
{
	public static class QuestEventType
	{
		public const int QUEST_QUALIFICATION_CONDITION_CHANGED = 1;

		public const int QUEST_SYNCED = 16;

		public const int QUEST_STARTED = 17;

		public const int QUEST_COMPLETED = 18;

		public const int QUEST_FAILED = 19;

		public const int QUEST_ABORTED = 20;

		public const int QUEST_RESET = 21;

		public const int QUEST_STEP_STARTED = 32;

		public const int QUEST_STEP_UPDATED = 33;

		public const int QUEST_STEP_COMPLETED = 34;

		public const int QUEST_RPC_ERROR = 255;
	}
}
