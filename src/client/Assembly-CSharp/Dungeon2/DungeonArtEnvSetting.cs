using UnityEngine;

namespace Dungeon2
{
	public class DungeonArtEnvSetting : MonoBehaviour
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

		[SerializeField]
		private Color _AmbientLightColor;

		[SerializeField]
		private Color _backgroundColor;

		[SerializeField]
		private Color _lightColor;

		[SerializeField]
		private float _lightIntensity;

		[SerializeField]
		private Vector3 _lightRotation;

		[SerializeField]
		private int _mapSize;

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

		public Color AmbientLightColor
		{
			get
			{
				return _AmbientLightColor;
			}
			set
			{
				_AmbientLightColor = value;
			}
		}

		public Color BackgroundColor
		{
			get
			{
				return _backgroundColor;
			}
			set
			{
				_backgroundColor = value;
			}
		}

		public Color LightColor
		{
			get
			{
				return _lightColor;
			}
			set
			{
				_lightColor = value;
			}
		}

		public float LightIntensity
		{
			get
			{
				return _lightIntensity;
			}
			set
			{
				_lightIntensity = value;
			}
		}

		public Vector3 LightRotation
		{
			get
			{
				return _lightRotation;
			}
			set
			{
				_lightRotation = value;
			}
		}

		public int MapSize
		{
			get
			{
				return _mapSize;
			}
			set
			{
				_mapSize = value;
			}
		}

		public void Apply(Camera cam, Light light)
		{
			RenderSettings.fog = _fog;
			RenderSettings.fogColor = _fogColor;
			RenderSettings.fogMode = _fogMode;
			RenderSettings.fogDensity = _fogDensity;
			RenderSettings.fogStartDistance = _fogStartDistance;
			RenderSettings.fogEndDistance = _fogEndDistance;
			if (cam != null)
			{
				cam.backgroundColor = _backgroundColor;
			}
			if (light != null)
			{
				light.color = _lightColor;
				light.intensity = _lightIntensity;
				light.transform.rotation = Quaternion.Euler(_lightRotation);
			}
		}
	}
}
