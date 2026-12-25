using System.Collections.Generic;
using Game.Player.Common;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIElementSpriteMap : MonoBehaviour
	{
		[SerializeField]
		private List<ElementSpriteData> _defineMap = new List<ElementSpriteData>();

		public string GetElementSpriteName(ElementType type)
		{
			for (int i = 0; i < _defineMap.Count; i++)
			{
				if (_defineMap[i].Type == type)
				{
					return _defineMap[i].SpriteName;
				}
			}
			return "None";
		}
	}
}
