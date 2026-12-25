using System;
using Game.Core.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Common
{
	[Serializable]
	public sealed class BscTweenableColor : ICloneable
	{
		[NonEditableField]
		[SerializeField]
		private float _time;

		[SerializeField]
		[NonEditableField]
		private Color _color;

		public float Time
		{
			get
			{
				return _time;
			}
			set
			{
				_time = Mathf.Clamp01(value);
			}
		}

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

		public object Clone()
		{
			return MemberwiseClone();
		}
	}
}
