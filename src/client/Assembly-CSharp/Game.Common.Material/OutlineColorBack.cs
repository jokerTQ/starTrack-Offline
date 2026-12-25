using UnityEngine;

namespace Game.Common.Material
{
	public class OutlineColorBack : OutlineColorHelper
	{
		public override string ExpectedShaderName => "Sugiyama/Toon/Color_UJ_Back";

		public OutlineColorBack()
		{
		}

		public OutlineColorBack(UnityEngine.Material mat)
			: base(mat)
		{
		}
	}
}
