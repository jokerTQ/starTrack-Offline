using UnityEngine;

namespace Game.Common.Material
{
	public class OutlineColorAlphaHelper : MaterialHelperBase
	{
		public override string ExpectedShaderName => "Sugiyama/Toon/Color_UJ";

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

		public Color InkColor
		{
			get
			{
				return base.Material.GetColor("_InkColor");
			}
			set
			{
				base.Material.SetColor("_InkColor", value);
			}
		}

		public float InkSize
		{
			get
			{
				return base.Material.GetFloat("_InkSize");
			}
			set
			{
				base.Material.SetFloat("_InkSize", value);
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

		public OutlineColorAlphaHelper()
		{
		}

		public OutlineColorAlphaHelper(UnityEngine.Material mat)
			: base(mat)
		{
		}
	}
}
