namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscKnockbackTimelineData : BscTimelineData
	{
		protected override BscTimeline OnDeserialize()
		{
			return new BscKnockbackTimeline(this);
		}
	}
}
