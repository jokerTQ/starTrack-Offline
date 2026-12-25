using UnityEngine;

namespace Game.Core.Res
{
	public class SimpleResBuilder : ResBuilderBase
	{
		public override Object Build()
		{
			SimpleResSpecBase simpleResSpecBase = (SimpleResSpecBase)base.Spec;
			Object @object = ((!simpleResSpecBase.CloneAsset) ? GetAssetPrototype<Object>(simpleResSpecBase.ResUri) : CloneAsset<Object>(simpleResSpecBase.ResUri));
			@object.name = simpleResSpecBase.ResUri.FileName;
			return @object;
		}
	}
}
