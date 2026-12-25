using TitanUtil;

namespace Game.Battle.Skill.Cinematic.Track
{
	public static class BscTrackFactory
	{
		public static BscTrack Create(BscTrackType type)
		{
			BscTrack result = null;
			switch (type)
			{
			case BscTrackType.Audio:
				result = new BscAudioTrack();
				break;
			case BscTrackType.Camera:
				result = new BscCameraTrack();
				break;
			case BscTrackType.Char:
				result = new BscCharTrack();
				break;
			case BscTrackType.Fx:
				result = new BscFxTrack();
				break;
			case BscTrackType.World:
				result = new BscWorldTrack();
				break;
			default:
				Log.Warn("Trying to create unsupported track type '{0}'", type);
				break;
			}
			return result;
		}
	}
}
