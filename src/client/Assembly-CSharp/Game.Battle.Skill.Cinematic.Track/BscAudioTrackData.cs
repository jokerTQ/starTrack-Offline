namespace Game.Battle.Skill.Cinematic.Track
{
	public sealed class BscAudioTrackData : BscTrackData
	{
		protected override BscTrack OnDeserialize()
		{
			return new BscAudioTrack(this);
		}
	}
}
