using System;
using System.Collections.Generic;
using Game.Gui.Component.Orbment.Common;
using Game.Player.Common;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Dashboard
{
	public sealed class UIDashboardLink : MonoBehaviour
	{
		[Serializable]
		public sealed class LinkElement
		{
			[SerializeField]
			private ElementType _element;

			[SerializeField]
			private UILabel _label;

			private ConditionalColorLabelHelper<int> _labelHelper;

			private ConditionalColorLabelHelper<int> LabelHelper
			{
				get
				{
					if (_labelHelper == null)
					{
						_labelHelper = new ConditionalColorLabelHelper<int>(_label);
						_labelHelper.AddConditionalColor(CompareSmall, Color.green);
						_labelHelper.AddConditionalColor(CompareLarge, Color.red);
						_labelHelper.AddConditionalColor(CompareZero, Color.gray);
						_labelHelper.AddConditionalColor(CompareEqual, Color.white);
					}
					return _labelHelper;
				}
			}

			public ElementType Element => _element;

			public int OriginalValue
			{
				get
				{
					return LabelHelper.OriginalValue;
				}
				set
				{
					LabelHelper.OriginalValue = value;
				}
			}

			public int Value
			{
				get
				{
					return LabelHelper.Value;
				}
				set
				{
					LabelHelper.Value = value;
				}
			}

			private static bool CompareSmall(int oldValue, int newValue)
			{
				return oldValue < newValue;
			}

			private static bool CompareLarge(int oldValue, int newValue)
			{
				return oldValue > newValue;
			}

			private static bool CompareZero(int oldValue, int newValue)
			{
				return newValue == 0;
			}

			private static bool CompareEqual(int oldValue, int newValue)
			{
				return oldValue == newValue;
			}
		}

		[SerializeField]
		private LinkElement[] _elements;

		public void SetOriginalValue(Dictionary<int, int> elements)
		{
			for (int i = 0; i < _elements.Length; i++)
			{
				LinkElement linkElement = _elements[i];
				linkElement.OriginalValue = (elements.ContainsKey((int)linkElement.Element) ? elements[(int)linkElement.Element] : 0);
			}
		}

		public void SetValue(Dictionary<int, int> elements)
		{
			for (int i = 0; i < _elements.Length; i++)
			{
				LinkElement linkElement = _elements[i];
				linkElement.Value = (elements.ContainsKey((int)linkElement.Element) ? elements[(int)linkElement.Element] : 0);
			}
		}
	}
}
