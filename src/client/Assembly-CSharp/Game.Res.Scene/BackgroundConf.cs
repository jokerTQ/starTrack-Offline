using Game.Res.Common;
using UnityEngine;

namespace Game.Res.Scene
{
	public class BackgroundConf : BaseGameConf
	{
		[SerializeField]
		private UnityEngine.Camera _camera;

		[SerializeField]
		private string _seriesName;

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

		public string SeriesName
		{
			get
			{
				return _seriesName;
			}
			set
			{
				_seriesName = value;
			}
		}

		public override void CloneProperties(BaseGameConf setting)
		{
			BackgroundConf backgroundConf = (BackgroundConf)setting;
			Camera = backgroundConf.Camera;
			SeriesName = backgroundConf.SeriesName;
		}
	}
}
