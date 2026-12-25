using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Exploration
{
	public class ExplorationResBuilder : ResBuilderBase
	{
		public override Object Build()
		{
			ExplorationResSpec explorationResSpec = (ExplorationResSpec)base.Spec;
			GameObject gameObject = CloneAsset<GameObject>(explorationResSpec.ResUri);
			if ((bool)gameObject)
			{
				gameObject.name = gameObject.name.Replace("(Clone)", string.Empty);
			}
			return gameObject;
		}

		public override void PostBuild(Object resObj)
		{
		}
	}
}
