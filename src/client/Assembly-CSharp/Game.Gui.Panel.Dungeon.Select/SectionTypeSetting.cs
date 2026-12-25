using System;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon.Select
{
	[Serializable]
	public class SectionTypeSetting
	{
		[SerializeField]
		public int secType;

		[SerializeField]
		public string typeSpriteName;

		[SerializeField]
		public Color typeColor;
	}
}
