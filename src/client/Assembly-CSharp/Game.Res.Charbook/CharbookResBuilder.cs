using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Charbook
{
	public class CharbookResBuilder : ResBuilderBase
	{
		public override Object Build()
		{
			CharbookResSpec charbookResSpec = (CharbookResSpec)base.Spec;
			GameObject gameObject = CloneAsset<GameObject>(charbookResSpec.ResUri);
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
