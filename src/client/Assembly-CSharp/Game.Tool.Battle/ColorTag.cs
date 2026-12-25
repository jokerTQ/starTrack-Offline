using System;
using Game.Core.Common.Json;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Tool.Battle
{
	[Serializable]
	public class ColorTag
	{
		[SerializeField]
		[JsonProperty]
		private float _value;

		[SerializeField]
		[JsonProperty]
		[JsonConverter(typeof(ColorConverter))]
		private Color _color;

		[JsonIgnore]
		public float Value => _value;

		[JsonIgnore]
		public Color Color => _color;

		public ColorTag(float value, Color color)
		{
			_value = value;
			_color = color;
		}
	}
}
