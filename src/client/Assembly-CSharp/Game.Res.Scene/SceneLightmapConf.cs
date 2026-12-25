using Game.Res.Common;
using UnityEngine;

namespace Game.Res.Scene
{
	public sealed class SceneLightmapConf : BaseGameConf
	{
		[SerializeField]
		private LightmapsMode _mode;

		[SerializeField]
		private LightmapTexture[] _textures = new LightmapTexture[0];

		public LightmapsMode Mode
		{
			get
			{
				return _mode;
			}
			set
			{
				_mode = value;
			}
		}

		public LightmapTexture[] Textures
		{
			get
			{
				return _textures;
			}
			set
			{
				_textures = value;
			}
		}

		public override void CloneProperties(BaseGameConf setting)
		{
			SceneLightmapConf sceneLightmapConf = (SceneLightmapConf)setting;
			Mode = sceneLightmapConf.Mode;
			Textures = sceneLightmapConf.Textures;
		}
	}
}
