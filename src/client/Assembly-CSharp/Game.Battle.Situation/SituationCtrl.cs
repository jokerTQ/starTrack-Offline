namespace Game.Battle.Situation
{
	public class SituationCtrl
	{
		private SituationBase MainSituation { get; set; }

		private SituationBase Situation { get; set; }

		public void AddSituation(SituationBase situation)
		{
			if (MainSituation == null)
			{
				MainSituation = situation;
			}
			else
			{
				Situation.SetSuccessor(situation);
			}
			Situation = situation;
		}

		public void Execute()
		{
			MainSituation.Handle();
		}
	}
}
