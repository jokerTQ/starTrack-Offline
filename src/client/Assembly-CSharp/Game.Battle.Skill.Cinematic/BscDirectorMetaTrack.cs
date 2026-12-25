using Game.Battle.Skill.Cinematic.Common;
using Game.Core.Extension;

namespace Game.Battle.Skill.Cinematic
{
	public sealed class BscDirectorMetaTrack : IBscDataSerializable<BscDirectorMetaTrackData>
	{
		public BscTrackKind Kind { get; set; }

		public BscTrackKind Multiplicity { get; set; }

		public int IncrementalDelay { get; set; }

		public int Index { get; set; }

		public string[] ResPaths { get; set; }

		public string AffectedTargetName => $"{Kind}{Index + 1}";

		public string AffectedTargetUid => string.Format("{0}/{1}", "TrackTarget", AffectedTargetName);

		public BscDirectorMetaTrack(BscDirectorMetaTrackData data = null)
		{
			Kind = data?.Kind ?? BscTrackKind.None;
			Multiplicity = data?.Multiplicity ?? BscTrackKind.None;
			IncrementalDelay = data?.IncrementalDelay ?? 0;
			Index = data?.Index ?? 0;
			ResPaths = ((data == null) ? new string[0] : data.ResPaths.ToArray());
		}

		public BscDirectorMetaTrackData Serialize()
		{
			BscDirectorMetaTrackData bscDirectorMetaTrackData = new BscDirectorMetaTrackData();
			bscDirectorMetaTrackData.Kind = Kind;
			bscDirectorMetaTrackData.Multiplicity = Multiplicity;
			bscDirectorMetaTrackData.IncrementalDelay = IncrementalDelay;
			bscDirectorMetaTrackData.Index = Index;
			bscDirectorMetaTrackData.ResPaths = ResPaths.ToArray();
			return bscDirectorMetaTrackData;
		}
	}
}
