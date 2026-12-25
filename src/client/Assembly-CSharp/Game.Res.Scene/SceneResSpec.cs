using System.IO;
using Game.Common;
using Game.Core.Asset;
using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Scene
{
	public class SceneResSpec : SimpleResSpecBase
	{
		public override string SpecName => base.ResUri.ToString();

		public AssetUri PrefabUri => base.ResUri;

		public override int Type => 14;

		public void SetPrefabToLoad(string path)
		{
			SetPrefabToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetPrefabToLoad(string folder, string name)
		{
			base.ResUri = ResUtil.ToAssetUri("art/scene", folder, name, AssetType.PREFAB, string.Empty);
			if (ClientPrefs.QUALITY_SETTING.QualityUseHighModel() && AssetUtil.CheckSystemSwitchHighModel())
			{
				AssetUri assetUri = ResUtil.ToAssetUri("art/scene_high", folder, name, AssetType.PREFAB, string.Empty);
				if (AssetUtil.CheckAssetDownlad(assetUri))
				{
					base.ResUri = assetUri;
				}
				else if (BR.GDeveLog)
				{
					Debug.Log("[SceneRes]場景模型沒有高模轉低模:" + name);
				}
			}
		}

		public override ResBuilderBase GetBuilder()
		{
			return new SceneResBuilder();
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackUntilGameObjectDestroyed;
		}
	}
}
