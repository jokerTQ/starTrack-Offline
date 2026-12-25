using Game.Core.Extension;
using UnityEngine;

namespace Game.Core.Res
{
	public class SimpleModelResBuilder : ResBuilderBase
	{
		public override Object Build()
		{
			SimpleModelResSpecBase simpleModelResSpecBase = (SimpleModelResSpecBase)base.Spec;
			GameObject gameObject = CloneAsset<GameObject>(simpleModelResSpecBase.PrefabUri);
			string text = simpleModelResSpecBase.PrefabUri.FileName;
			if (simpleModelResSpecBase.AnimCtrlUri != null)
			{
				Animator orAddComponent = gameObject.GetOrAddComponent<Animator>();
				orAddComponent.runtimeAnimatorController = GetAssetPrototype<RuntimeAnimatorController>(simpleModelResSpecBase.AnimCtrlUri);
				text = $"{text}({simpleModelResSpecBase.AnimCtrlUri.FileName})";
			}
			gameObject.name = text;
			return gameObject;
		}
	}
}
