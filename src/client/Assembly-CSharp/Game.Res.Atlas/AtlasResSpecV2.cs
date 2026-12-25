using System.IO;
using Game.Core.Asset;
using Game.Core.Res;
using Game.Utility;
using UnityEngine;

namespace Game.Res.Atlas
{
	public class AtlasResSpecV2 : SimpleResSpecBase
	{
		private bool _mbNeedCheckTrackable = true;

		public override string SpecName => base.ResUri.ToString();

		public override bool NeedCheckTrackable => _mbNeedCheckTrackable;

		public UISprite Sprite { get; private set; }

		public override bool CloneAsset => false;

		public override int Type => 3;

		public void Dispose()
		{
			Sprite = null;
		}

		public void SetPathToLoad(string path)
		{
			SetPathToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetPathToLoad(string path, string atlasName)
		{
			base.ResUri = ResUtil.ToAssetUri("ngui/atlases", path, atlasName, AssetType.PREFAB, string.Empty);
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
			return new AtlasResBuilderV2();
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackAtlasReferences;
		}

		public void SetDontCheckTrackable()
		{
			_mbNeedCheckTrackable = false;
		}
	}
}
