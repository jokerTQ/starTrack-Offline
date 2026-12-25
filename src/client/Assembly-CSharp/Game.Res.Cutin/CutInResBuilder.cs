using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Cutin
{
	public class CutInResBuilder : SimpleResBuilder
	{
		public override Object Build()
		{
			CutInResSpec cutInResSpec = (CutInResSpec)base.Spec;
			GameObject gameObject = (GameObject)base.Build();
			gameObject.name = $"{(ResType)base.Spec.Type}({cutInResSpec.ResUri.FileName})";
			CutInRes component = gameObject.GetComponent<CutInRes>();
			component.Init();
			return component;
		}

		public override void PostBuild(Object resObj)
		{
		}
	}
}
