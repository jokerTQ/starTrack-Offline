using System;
using UnityEngine;

namespace Game.Res.Scene
{
	[Serializable]
	public sealed class LightmapTexture
	{
		[SerializeField]
		private Texture2D _far;

		[SerializeField]
		private Texture2D _near;

		public Texture2D Far
		{
			get
			{
				return _far;
			}
			set
			{
				_far = value;
			}
		}

		public Texture2D Near
		{
			get
			{
				return _near;
			}
			set
			{
				_near = value;
			}
		}
	}
}
