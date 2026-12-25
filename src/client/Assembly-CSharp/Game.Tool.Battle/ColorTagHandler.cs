using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Tool.Battle
{
	[Serializable]
	public class ColorTagHandler
	{
		[SerializeField]
		private List<ColorTag> _tags;

		public ColorTagHandler()
		{
			_tags = GetDefaultTags();
		}

		public ColorTagHandler(List<ColorTag> tags)
		{
			_tags = tags;
		}

		public static ColorTagHandler GetByPlayerPref(string key)
		{
			List<ColorTag> list = null;
			string @string = PlayerPrefs.GetString(key, string.Empty);
			if (@string == string.Empty)
			{
				list = GetDefaultTags();
			}
			try
			{
				list = JsonConvert.DeserializeObject<List<ColorTag>>(@string);
			}
			finally
			{
			}
			if (list == null)
			{
				list = GetDefaultTags();
			}
			return new ColorTagHandler(list);
		}

		public static void SetPlayerPref(ColorTagHandler handler, string key)
		{
			string text = JsonConvert.SerializeObject(handler._tags);
			if (text != string.Empty)
			{
				PlayerPrefs.SetString(key, text);
			}
		}

		private static List<ColorTag> GetDefaultTags()
		{
			List<ColorTag> list = new List<ColorTag>();
			list.Add(new ColorTag(0f, Color.white));
			list.Add(new ColorTag(100f, Color.yellow));
			list.Add(new ColorTag(150f, Color.red));
			return list;
		}

		private static int SortTags(ColorTag a, ColorTag b)
		{
			if (a.Value > b.Value)
			{
				return 1;
			}
			if (a.Value < b.Value)
			{
				return -1;
			}
			return 0;
		}

		public Color GetColor(float value)
		{
			Color result = Color.white;
			List<ColorTag> list = new List<ColorTag>(_tags);
			list.Sort(SortTags);
			for (int i = 0; i < list.Count; i++)
			{
				if (value >= list[i].Value)
				{
					result = list[i].Color;
					continue;
				}
				return result;
			}
			return result;
		}
	}
}
