using Game.Battle.Skill.Cinematic.Common;

namespace Game.Battle.Skill.Cinematic
{
	public sealed class BscDirectorMetaAnchor : IBscDataSerializable<BscDirectorMetaAnchorData>
	{
		public string ResPath { get; set; }

		public BscDirectorMetaAnchor(BscDirectorMetaAnchorData data = null)
		{
			ResPath = ((data == null) ? string.Empty : data.ResPath);
		}

		public BscDirectorMetaAnchorData Serialize()
		{
			BscDirectorMetaAnchorData bscDirectorMetaAnchorData = new BscDirectorMetaAnchorData();
			bscDirectorMetaAnchorData.ResPath = ResPath;
			return bscDirectorMetaAnchorData;
		}
	}
}
