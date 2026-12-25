using System;
using System.Collections.Generic;
using System.Linq;
using Game.Player.Common;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	[RequireComponent(typeof(UITable))]
	public class UIElementTable : MonoBehaviour
	{
		[SerializeField]
		private UIElementSetting[] _elementSettings = new UIElementSetting[0];

		[SerializeField]
		private UIElement[] _elements = new UIElement[0];

		[SerializeField]
		private bool _filterZeroElement = true;

		private UITable _table;

		private Dictionary<ElementType, UIElementSetting> _elementSettingLookup;

		public Dictionary<int, int> Elements
		{
			set
			{
				int num = 0;
				if (value != null)
				{
					Dictionary<int, int> dictionary = FilterElements(value);
					Array values = Enum.GetValues(typeof(ElementType));
					for (int i = 0; i < values.Length; i++)
					{
						ElementType key = (ElementType)(int)values.GetValue(i);
						if (dictionary.ContainsKey((int)key))
						{
							if (num >= _elements.Length)
							{
								break;
							}
							UIElement uIElement = _elements[num++];
							uIElement.gameObject.SetGoActive(bActive: true);
							if (ElementSettingLookup.TryGetValue(key, out var value2))
							{
								uIElement.Type = value2.type;
								AtlasUtil.LoadAtlas(value2.iconId, uIElement.Icon, LoadAtlasOptions.MakePixelPerfect);
							}
							uIElement.Label.text = $"x{dictionary[(int)key].ToString()}";
						}
					}
				}
				for (int j = num; j < _elements.Length; j++)
				{
					_elements[j].gameObject.SetGoActive(bActive: false);
				}
			}
		}

		public UITable Table
		{
			get
			{
				if (_table == null)
				{
					_table = GetComponent<UITable>();
				}
				return _table;
			}
		}

		private Dictionary<ElementType, UIElementSetting> ElementSettingLookup
		{
			get
			{
				if (_elementSettingLookup == null)
				{
					_elementSettingLookup = _elementSettings.ToDictionary((UIElementSetting item) => item.type);
				}
				return _elementSettingLookup;
			}
		}

		private Dictionary<int, int> FilterElements(Dictionary<int, int> elements)
		{
			Dictionary<int, int> dictionary;
			if (_filterZeroElement)
			{
				dictionary = new Dictionary<int, int>();
				using (Dictionary<int, int>.Enumerator enumerator = elements.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Value != 0)
						{
							dictionary[enumerator.Current.Key] = enumerator.Current.Value;
						}
					}
				}
			}
			else
			{
				dictionary = new Dictionary<int, int>(elements);
			}
			return dictionary;
		}
	}
}
