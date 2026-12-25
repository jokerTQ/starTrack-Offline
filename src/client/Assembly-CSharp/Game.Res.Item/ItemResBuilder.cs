using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Item
{
	public class ItemResBuilder : SimpleResBuilder
	{
		public override Object Build()
		{
			GameObject gameObject = (GameObject)base.Build();
			gameObject.name = $"{(ResType)base.Spec.Type}({gameObject.name})";
			return gameObject.AddComponent<ItemRes>();
		}
	}
}
