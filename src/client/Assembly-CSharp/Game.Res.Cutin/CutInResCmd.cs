using Game.Core.Res;
using Game.Design;

namespace Game.Res.Cutin
{
	public class CutInResCmd : ResAgentCmd<CutInRes>
	{
		public CutInResCmd(int id)
			: base(2, acceptFailure: false)
		{
			string designAtlas = GetDesignAtlas(id);
			designAtlas = $"{designAtlas}_cutin_pack";
			base.Spec = GetSpec(designAtlas);
			base.Options = ResAcquireOptions.None;
		}

		public CutInResCmd(int id, int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
			string designAtlas = GetDesignAtlas(id);
			designAtlas = $"{designAtlas}_cutin_pack";
			base.Spec = GetSpec(designAtlas);
			base.Options = ResAcquireOptions.None;
		}

		public CutInResCmd(string path)
			: base(2, acceptFailure: false)
		{
			path = $"{path}_cutin_pack";
			base.Spec = GetSpec(path);
			base.Options = ResAcquireOptions.None;
		}

		public CutInResCmd(string path, int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
			path = $"{path}_cutin_pack";
			base.Spec = GetSpec(path);
			base.Options = ResAcquireOptions.None;
		}

		public CutInResSpec GetSpec(string path)
		{
			return new CutInResSpec(path);
		}

		protected override void OnSuccess()
		{
		}

		private static string GetDesignAtlas(int id)
		{
			return (!RTDesignUtil.SpriteForm.HasRow(id)) ? string.Empty : RTDesignUtil.SpriteForm.GetRow(id).Atlas;
		}
	}
}
