using Game.Core.Res;

namespace Game.Res.Atlas
{
	public class AtlasResCmd : ResAgentCmd<AtlasRes>
	{
		private string _defaultpath = string.Empty;

		public string Defaultpath
		{
			get
			{
				return _defaultpath;
			}
			set
			{
				_defaultpath = value;
				AtlasResSpec atlasResSpec = (AtlasResSpec)base.Spec;
				atlasResSpec.SetDefaultPath(value);
			}
		}

		public AtlasResCmd(string path)
			: base(2, acceptFailure: false)
		{
			base.Spec = GetSpec(path);
			base.Options = ResAcquireOptions.None;
		}

		public AtlasResCmd(string path, int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
			base.Spec = GetSpec(path);
			base.Options = ResAcquireOptions.None;
		}

		public AtlasResSpec GetSpec(string path)
		{
			AtlasResSpec atlasResSpec = new AtlasResSpec();
			atlasResSpec.SetPathToLoad(path);
			atlasResSpec.DefaultUri = DefaultUris.Atlas;
			return atlasResSpec;
		}

		protected override void OnSuccess()
		{
		}
	}
}
