using Game.Res.Common;
using UnityEngine;

namespace Game.Res.Scene
{
	public sealed class SceneRenderConf : BaseGameConf
	{
		[SerializeField]
		private bool _fog;

		[SerializeField]
		private Color _fogColor;

		[SerializeField]
		private FogMode _fogMode;

		[SerializeField]
		private float _fogDensity;

		[SerializeField]
		private float _fogStartDistance;

		[SerializeField]
		private float _fogEndDistance;

		public bool Fog
		{
			get
			{
				return _fog;
			}
			set
			{
				_fog = value;
			}
		}

		public Color FogColor
		{
			get
			{
				return _fogColor;
			}
			set
			{
				_fogColor = value;
			}
		}

		public FogMode FogMode
		{
			get
			{
				return _fogMode;
			}
			set
			{
				_fogMode = value;
			}
		}

		public float FogDensity
		{
			get
			{
				return _fogDensity;
			}
			set
			{
				_fogDensity = value;
			}
		}

		public float FogStartDistance
		{
			get
			{
				return _fogStartDistance;
			}
			set
			{
				_fogStartDistance = value;
			}
		}

		public float FogEndDistance
		{
			get
			{
				return _fogEndDistance;
			}
			set
			{
				_fogEndDistance = value;
			}
		}

		public override void CloneProperties(BaseGameConf setting)
		{
			SceneRenderConf sceneRenderConf = (SceneRenderConf)setting;
			Fog = sceneRenderConf.Fog;
			FogColor = sceneRenderConf.FogColor;
			FogMode = sceneRenderConf.FogMode;
			FogDensity = sceneRenderConf.FogDensity;
			FogStartDistance = sceneRenderConf.FogStartDistance;
			FogEndDistance = sceneRenderConf.FogEndDistance;
		}
	}
}
