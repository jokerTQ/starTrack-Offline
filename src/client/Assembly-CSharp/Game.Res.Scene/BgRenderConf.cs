using Game.Res.Common;
using UnityEngine;

namespace Game.Res.Scene
{
	public class BgRenderConf : BaseGameConf
	{
		[SerializeField]
		private UnityEngine.Camera _camera;

		[SerializeField]
		private Color _color;

		public UnityEngine.Camera Camera
		{
			get
			{
				return _camera;
			}
			set
			{
				_camera = value;
			}
		}

		public Color BgColor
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

		public override void CloneProperties(BaseGameConf setting)
		{
			BgRenderConf bgRenderConf = (BgRenderConf)setting;
			Camera = bgRenderConf.Camera;
			BgColor = bgRenderConf.BgColor;
		}
	}
}
