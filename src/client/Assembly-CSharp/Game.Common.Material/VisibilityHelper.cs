using UnityEngine;

namespace Game.Common.Material
{
	public sealed class VisibilityHelper : MaterialHelperBase
	{
		public override string ExpectedShaderName => "Image FX/Visibility";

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

		public float Alpha
		{
			get
			{
				return base.Material.GetFloat("_Alpha");
			}
			set
			{
				base.Material.SetFloat("_Alpha", value);
			}
		}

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

		public VisibilityHelper()
		{
		}

		public VisibilityHelper(UnityEngine.Material mat)
			: base(mat)
		{
		}
	}
}
