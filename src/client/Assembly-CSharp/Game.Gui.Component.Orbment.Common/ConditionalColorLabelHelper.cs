using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public sealed class ConditionalColorLabelHelper<T>
	{
		private sealed class ConditionalColor
		{
			public Func<T, T, bool> condition;

			public Color color;
		}

		private UILabel _label;

		private List<ConditionalColor> _colors;

		private T _originalValue;

		private T _value;

		public T OriginalValue
		{
			get
			{
				return _originalValue;
			}
			set
			{
				_originalValue = value;
				UpdateColor();
			}
		}

		public T Value
		{
			get
			{
				return _value;
			}
			set
			{
				_value = value;
				_label.text = Value.ToString();
				UpdateColor();
			}
		}

		public ConditionalColorLabelHelper(UILabel label)
		{
			_label = label;
			_colors = new List<ConditionalColor>();
		}

		public void AddConditionalColor(Func<T, T, bool> condition, Color color)
		{
			_colors.Add(new ConditionalColor
			{
				condition = condition,
				color = color
			});
		}

		private void UpdateColor()
		{
			for (int i = 0; i < _colors.Count; i++)
			{
				if (_colors[i].condition(OriginalValue, Value))
				{
					_label.color = _colors[i].color;
					break;
				}
			}
		}
	}
}
