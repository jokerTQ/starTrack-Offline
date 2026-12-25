using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Atlas
{
	public class AtlasResBuilder : ResBuilderBase
	{
		public override Object Build()
		{
			AtlasResSpec atlasResSpec = (AtlasResSpec)base.Spec;
			GameObject gameObject = (GameObject)CloneAsset(atlasResSpec.ResUri);
			gameObject.name = atlasResSpec.ResUri.FileName;
			AtlasRes atlasRes = gameObject.AddComponent<AtlasRes>();
			atlasRes.InitAtlas();
			return atlasRes;
		}

		public override void PostBuild(Object resObj)
		{
			AtlasRes atlasRes = (AtlasRes)resObj;
			atlasRes.Sprite = ((AtlasResSpec)base.Spec).Sprite;
		}
	}
}
