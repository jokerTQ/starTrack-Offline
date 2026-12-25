using UnityEngine;

namespace Game.Common.Material
{
	public class UnityTransparentDiffuse : MaterialHelperBase
	{
		public override string ExpectedShaderName => "Transparent/Diffuse";

		public Color Color
		{
			get
			{
				return base.Material.GetColor("_Color");
			}
			set
			{
				base.Material.SetColor("_Color", value);
			}
		}

		public Texture RenderTexture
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

		public UnityTransparentDiffuse()
		{
		}

		public UnityTransparentDiffuse(UnityEngine.Material mat)
			: base(mat)
		{
		}
	}
}
