using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Fx
{
	public class FxResBuilder : SimpleResBuilder
	{
		public override Object Build()
		{
			GameObject gameObject = (GameObject)base.Build();
			gameObject.name = $"{(ResType)base.Spec.Type}({gameObject.name})";
			return gameObject.AddComponent<FxRes>();
		}
	}
}
