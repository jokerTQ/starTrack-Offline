using Game.Battle.Skill.Cinematic.Common;

namespace Game.Battle.Skill.Cinematic
{
	public sealed class BscDirectorMetaTake : IBscDataSerializable<BscDirectorMetaTakeData>
	{
		public int Overlapping { get; set; }

		public BscTrackKind Multiplicity { get; set; }

		public int IncrementalDelay { get; set; }

		public string ResPath { get; set; }

		public BscDirectorMetaTake(BscDirectorMetaTakeData data = null)
		{
			Overlapping = data?.Overlapping ?? 0;
			Multiplicity = data?.Multiplicity ?? BscTrackKind.None;
			IncrementalDelay = data?.IncrementalDelay ?? 0;
			ResPath = ((data == null) ? string.Empty : data.ResPath);
		}

		public BscDirectorMetaTakeData Serialize()
		{
			BscDirectorMetaTakeData bscDirectorMetaTakeData = new BscDirectorMetaTakeData();
			bscDirectorMetaTakeData.Multiplicity = Multiplicity;
			bscDirectorMetaTakeData.IncrementalDelay = IncrementalDelay;
			bscDirectorMetaTakeData.Overlapping = Overlapping;
			bscDirectorMetaTakeData.ResPath = ResPath;
			return bscDirectorMetaTakeData;
		}
	}
}
