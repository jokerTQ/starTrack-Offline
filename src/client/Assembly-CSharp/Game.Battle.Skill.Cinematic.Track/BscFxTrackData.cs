namespace Game.Battle.Skill.Cinematic.Track
{
	public sealed class BscFxTrackData : BscTrackData
	{
		protected override BscTrack OnDeserialize()
		{
			return new BscFxTrack(this);
		}
	}
}
