using System.IO;
using Game.Core.Asset;
using Game.Core.Res;
using Game.Utility;
using UnityEngine;

namespace Game.Res.Atlas
{
	public class AtlasResSpec : SimpleResSpecBase
	{
		public override string SpecName => base.ResUri.ToString();

		public UISprite Sprite { get; private set; }

		public override int Type => 3;

		public void Dispose()
		{
			base.DefaultUri = null;
			base.ResUri = null;
			Sprite = null;
		}

		public void SetPathToLoad(string path)
		{
			if (path == null || path == string.Empty)
			{
				path = DefaultUris.Atlas.FileName;
			}
			SetPathToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetPathToLoad(string path, string atlasName)
		{
			base.ResUri = ResUtil.ToAssetUri("ngui/atlases", path, atlasName, AssetType.PREFAB, string.Empty);
			base.ResUri = AssetIntUtil.ReplaceAssetUri(base.ResUri);
		}

		public void SetDefaultPath(string path)
		{
			base.DefaultUri = ResUtil.ToAssetUri("ngui/atlases", Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path), AssetType.PREFAB, string.Empty);
			base.ResUri = AssetIntUtil.ReplaceAssetUri(base.ResUri);
		}

		public void SetUISprite(GameObject go)
		{
			UISprite component = go.GetComponent<UISprite>();
			SetUISprite(component);
		}

		public void SetUISprite(UISprite sprite)
		{
			Sprite = sprite;
		}

		public override ResBuilderBase GetBuilder()
		{
			return new AtlasResBuilder();
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackUntilGameObjectDestroyed;
		}
	}
}
