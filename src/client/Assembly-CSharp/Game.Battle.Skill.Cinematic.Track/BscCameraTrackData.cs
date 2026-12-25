namespace Game.Battle.Skill.Cinematic.Track
{
	public sealed class BscCameraTrackData : BscTrackData
	{
		protected override BscTrack OnDeserialize()
		{
			return new BscCameraTrack(this);
		}
	}
}
