namespace Game.Battle.Skill.Cinematic.Track
{
	public sealed class BscCharTrackData : BscTrackData
	{
		protected override BscTrack OnDeserialize()
		{
			return new BscCharTrack(this);
		}
	}
}
