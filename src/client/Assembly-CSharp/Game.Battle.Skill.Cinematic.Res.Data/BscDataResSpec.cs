using System.IO;
using Game.Core.Res;

namespace Game.Battle.Skill.Cinematic.Res.Data
{
	public sealed class BscDataResSpec : SimpleResSpecBase
	{
		public override string SpecName => base.ResUri.ToString();

		public override int Type => 19;

		public override bool CloneAsset => false;

		public void SetDataToLoad(string path)
		{
			SetDataToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetDataToLoad(string folder, string name)
		{
			base.ResUri = ResUtil.ToAssetUri("data/battle/skill/data", folder, name, typeof(BscDataRes), ".asset");
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.None;
		}
	}
}
