using System;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon
{
	[Serializable]
	public struct DungeonMapSetting
	{
		public PointType pointType;

		public Color32 color;

		public MapDrawType drawType;

		public int priority;
	}
}
