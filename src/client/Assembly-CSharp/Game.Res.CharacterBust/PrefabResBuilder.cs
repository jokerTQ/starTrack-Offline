using Game.Core.Res;
using UnityEngine;

namespace Game.Res.CharacterBust
{
	public class PrefabResBuilder : ResBuilderBase
	{
		public override Object Build()
		{
			ChatacterBustSpec chatacterBustSpec = (ChatacterBustSpec)base.Spec;
			return CloneAsset<GameObject>(chatacterBustSpec.ResUri);
		}

		public override void PostBuild(Object resObj)
		{
		}
	}
}
