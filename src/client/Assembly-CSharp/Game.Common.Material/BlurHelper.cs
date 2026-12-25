using UnityEngine;

namespace Game.Common.Material
{
	public sealed class BlurHelper : MaterialHelperBase
	{
		public override string ExpectedShaderName => "Image FX/Blur/Blur";

		public Texture MainTexture
		{
			get
			{
				return base.Material.GetTexture("_MainTex");
			}
			set
			{
				base.Material.SetTexture("_MainTex", value);
			}
		}

		public Vector2 MainTextureOffset
		{
			get
			{
				return base.Material.GetTextureOffset("_MainTex");
			}
			set
			{
				base.Material.SetTextureOffset("_MainTex", value);
			}
		}

		public BlurHelper()
		{
		}

		public BlurHelper(UnityEngine.Material mat)
			: base(mat)
		{
		}
	}
}
