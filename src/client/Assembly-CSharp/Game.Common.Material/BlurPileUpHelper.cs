using UnityEngine;

namespace Game.Common.Material
{
	public sealed class BlurPileUpHelper : MaterialHelperBase
	{
		public override string ExpectedShaderName => "Image FX/Blur/Pile Up Blur";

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

		public Texture BeforeTexture
		{
			get
			{
				return base.Material.GetTexture("_MainTex2");
			}
			set
			{
				base.Material.SetTexture("_MainTex2", value);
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

		public BlurPileUpHelper()
		{
		}

		public BlurPileUpHelper(UnityEngine.Material mat)
			: base(mat)
		{
		}
	}
}
