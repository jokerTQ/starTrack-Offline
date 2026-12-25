using System;
using UnityEngine;

namespace Game.Battle.Role.Doll
{
	[Serializable]
	public class OutlineDataSet
	{
		public Color _color;

		public Color _inkColor;

		public float _inkSize;

		public Color Color
		{
			get
			{
				return _color;
			}
			set
			{
				_color = value;
			}
		}

		public Color InkColor
		{
			get
			{
				return _inkColor;
			}
			set
			{
				_inkColor = value;
			}
		}

		public float InkSize
		{
			get
			{
				return _inkSize;
			}
			set
			{
				_inkSize = value;
			}
		}
	}
}
