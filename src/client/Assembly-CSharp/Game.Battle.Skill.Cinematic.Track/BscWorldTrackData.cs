namespace Game.Battle.Skill.Cinematic.Track
{
	public sealed class BscWorldTrackData : BscTrackData
	{
		protected override BscTrack OnDeserialize()
		{
			return new BscWorldTrack(this);
		}
	}
}
