using Game.Core.Res;
using Game.Res;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Res.Anchor
{
	public sealed class BscAnchorResBuilder : SimpleResBuilder
	{
		public override Object Build()
		{
			GameObject gameObject = (GameObject)base.Build();
			gameObject.name = $"{(Game.Res.ResType)base.Spec.Type}({gameObject.name})";
			return gameObject.AddComponent<BscAnchorRes>();
		}
	}
}
