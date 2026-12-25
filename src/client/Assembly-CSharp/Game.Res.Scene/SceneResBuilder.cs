using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Scene
{
	public class SceneResBuilder : SimpleResBuilder
	{
		public override Object Build()
		{
			GameObject gameObject = (GameObject)base.Build();
			gameObject.name = $"{(ResType)base.Spec.Type}({gameObject.name})";
			return gameObject.AddComponent<SceneRes>();
		}
	}
}
