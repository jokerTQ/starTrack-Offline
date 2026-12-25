using Game.Res.Common;
using UnityEngine;

namespace Game.Res.Scene
{
	public class DirectionalLightConf : BaseGameConf
	{
		[SerializeField]
		private Light _light;

		[SerializeField]
		private Color _color;

		[SerializeField]
		private float _intensity;

		[SerializeField]
		private Vector3 _rotation;

		public Light Light
		{
			get
			{
				return _light;
			}
			set
			{
				_light = value;
			}
		}

		public Color LightColor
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

		public float Intensity
		{
			get
			{
				return _intensity;
			}
			set
			{
				_intensity = value;
			}
		}

		public Vector3 Rotation
		{
			get
			{
				return _rotation;
			}
			set
			{
				_rotation = value;
			}
		}

		public override void CloneProperties(BaseGameConf setting)
		{
			DirectionalLightConf directionalLightConf = (DirectionalLightConf)setting;
			Light = directionalLightConf.Light;
			Intensity = directionalLightConf.Intensity;
			Rotation = directionalLightConf.Rotation;
		}
	}
}
