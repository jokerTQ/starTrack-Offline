using System.Collections.Generic;
using Game.Gui.Panel.Dungeon.Request;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon.Layer
{
	public abstract class BaseDrawer
	{
		private Dictionary<PointType, Color> ColorSetting;

		protected MapInfoCollector MapInfoCollector;

		protected int mapSize;

		public DungeonMapTexure MapTexture { get; set; }

		public BaseDrawer(MapInfoCollector updater, int mapsize)
		{
			MapInfoCollector = updater;
			mapSize = mapsize;
			ColorSetting = new Dictionary<PointType, Color>();
			MapTexture = new DungeonMapTexure(mapSize);
		}

		public void Init(Material mat)
		{
			string textureName = GetTextureName();
			mat.SetTextureScale(textureName, new Vector2(0.98f, 0.98f));
			mat.SetTextureOffset(textureName, new Vector2(0.001f, 0.001f));
			mat.SetTexture(textureName, MapTexture.Texture);
			OnInit();
		}

		public Color GetColor(PointType type)
		{
			if (ColorSetting.ContainsKey(type))
			{
				return ColorSetting[type];
			}
			return Color.clear;
		}

		public void AddSetting(DungeonMapSetting setting)
		{
			if (ColorSetting.ContainsKey(setting.pointType))
			{
				ColorSetting[setting.pointType] = setting.color;
			}
			else
			{
				ColorSetting.Add(setting.pointType, setting.color);
			}
		}

		protected abstract void OnInit();

		public abstract string GetTextureName();

		public virtual void Update()
		{
		}

		public abstract void Destroy();
	}
}
