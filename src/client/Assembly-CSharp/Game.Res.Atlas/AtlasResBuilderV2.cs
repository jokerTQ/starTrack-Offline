using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Atlas
{
	public class AtlasResBuilderV2 : ResBuilderBase
	{
		public override Object Build()
		{
			AtlasResSpecV2 atlasResSpecV = (AtlasResSpecV2)base.Spec;
			return GetAssetPrototype<Object>(atlasResSpecV.ResUri);
		}

		public override void PostBuild(Object resObj)
		{
		}
	}
}
