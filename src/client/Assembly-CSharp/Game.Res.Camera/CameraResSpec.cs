using System.IO;
using Game.Core.Asset;
using Game.Core.Res;

namespace Game.Res.Camera
{
	public class CameraResSpec : SimpleModelResSpecBase
	{
		public override string SpecName => base.PrefabUri.ToString();

		public override int Type => 5;

		public void SetPrefabToLoad(string path)
		{
			SetPrefabToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetPrefabToLoad(string folder, string name)
		{
			base.PrefabUri = ResUtil.ToAssetUri("art/camera", folder, name, AssetType.PREFAB, string.Empty);
		}

		public void SetAnimCtrlToLoad(string path)
		{
			SetAnimCtrlToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetAnimCtrlToLoad(string folder, string name)
		{
			base.AnimCtrlUri = ResUtil.ToAssetUri("art/camera", folder, name, AssetType.ANIMATOR_CONTROLLER, string.Empty);
		}

		public override ResBuilderBase GetBuilder()
		{
			return new CameraResBuilder();
		}
	}
}
