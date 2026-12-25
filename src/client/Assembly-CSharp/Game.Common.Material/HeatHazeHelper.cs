using UnityEngine;

namespace Game.Common.Material
{
	public sealed class HeatHazeHelper : MaterialHelperBase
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

		public Texture NormalTexture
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

		public float Affecth
		{
			get
			{
				return base.Material.GetFloat("_Affecth");
			}
			set
			{
				base.Material.SetFloat("_Affecth", value);
			}
		}

		public HeatHazeHelper()
		{
		}

		public HeatHazeHelper(UnityEngine.Material mat)
			: base(mat)
		{
		}
	}
}
