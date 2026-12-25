using UnityEngine;

namespace Game.Common.Material
{
	public sealed class OutlineObscuredObjectHelper : MaterialHelperBase
	{
		public override string ExpectedShaderName => "Image FX/Outline Obscured Object";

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

		public Texture CutSilhouetteTexture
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

		public Texture ObjectDepthTexture
		{
			get
			{
				return base.Material.GetTexture("_ObjectDepth");
			}
			set
			{
				base.Material.SetTexture("_ObjectDepth", value);
			}
		}

		public Texture MainDepthTexture
		{
			get
			{
				return base.Material.GetTexture("_MainDepth");
			}
			set
			{
				base.Material.SetTexture("_MainDepth", value);
			}
		}

		public Texture ActorDepthTexture
		{
			get
			{
				return base.Material.GetTexture("_ActorDepth");
			}
			set
			{
				base.Material.SetTexture("_ActorDepth", value);
			}
		}

		public OutlineObscuredObjectHelper()
		{
		}

		public OutlineObscuredObjectHelper(UnityEngine.Material mat)
			: base(mat)
		{
		}
	}
}
