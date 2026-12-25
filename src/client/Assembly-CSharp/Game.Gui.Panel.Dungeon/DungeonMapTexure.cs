using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon
{
	public class DungeonMapTexure
	{
		private Color32[] _colors;

		private Texture2D _texture;

		public Color32[] Colors => _colors;

		public Texture2D Texture => _texture;

		public DungeonMapTexure(int size, Color32 initColor)
			: this(size)
		{
			int num = _colors.Length;
			for (int i = 0; i < num; i++)
			{
				_colors[i] = initColor;
			}
			Apply();
		}

		public DungeonMapTexure(int size)
		{
			_colors = new Color32[size * size];
			_texture = new Texture2D(size, size, TextureFormat.ARGB32, mipmap: false);
			_texture.filterMode = FilterMode.Point;
			_texture.wrapMode = TextureWrapMode.Clamp;
		}

		public void ClearColor(int index)
		{
			ref Color32 reference = ref _colors[index];
			reference = Color.clear;
		}

		public void ClearColor(IList<int> list)
		{
			IEnumerator enumerator = list.GetEnumerator();
			while (enumerator.MoveNext())
			{
				int index = (int)enumerator.Current;
				ClearColor(index);
			}
		}

		public void SetPixelColor(int index, Color32 color)
		{
			if (index < _colors.Length)
			{
				_colors[index] = color;
			}
		}

		public void Apply()
		{
			_texture.SetPixels32(_colors);
			_texture.Apply();
		}
	}
}
