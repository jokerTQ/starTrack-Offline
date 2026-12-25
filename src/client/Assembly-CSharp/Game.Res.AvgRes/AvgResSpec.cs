using System.IO;
using Game.Avg;
using Game.Core.Res;

namespace Game.Res.AvgRes
{
	public sealed class AvgResSpec : SimpleResSpecBase
	{
		public override string SpecName => base.ResUri.ToString();

		public override int Type => 16;

		public void SetDataToLoad(string path)
		{
			SetDataToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetDataToLoad(string folder, string name)
		{
			base.ResUri = ResUtil.ToAssetUri(folder, null, name, typeof(AvgPlayData), ".asset");
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.None;
		}
	}
}
