using Game.Core.Res;

namespace Game.Res.Fx
{
	public class FxResCmd : ResAgentCmd<FxRes>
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
				FxResSpec fxResSpec = (FxResSpec)base.Spec;
				fxResSpec.SetDefaultPath(value);
			}
		}

		public FxResCmd(string path)
			: base(2, acceptFailure: false)
		{
			base.Spec = GetSpec(path);
			base.Options = ResAcquireOptions.None;
		}

		public FxResCmd(string path, int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
			base.Spec = GetSpec(path);
			base.Options = ResAcquireOptions.None;
		}

		public FxResSpec GetSpec(string path)
		{
			FxResSpec fxResSpec = new FxResSpec();
			fxResSpec.SetPrefabToLoad(path);
			fxResSpec.DefaultUri = fxResSpec.ResUri;
			return fxResSpec;
		}

		protected override void OnSuccess()
		{
		}
	}
}
