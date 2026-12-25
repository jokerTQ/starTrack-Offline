using Game.Core.Res;

namespace Game.Res.Item
{
	public class ItemResCmd : ResAgentCmd<ItemRes>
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
				ItemResSpec itemResSpec = (ItemResSpec)base.Spec;
				itemResSpec.SetDefaultPath(value);
			}
		}

		public ItemResCmd(string path)
			: base(2, acceptFailure: false)
		{
			base.Spec = GetSpec(path);
			base.Options = ResAcquireOptions.None;
		}

		public ItemResCmd(string path, int tryMaxLimit, bool acceptFailure)
			: base(tryMaxLimit, acceptFailure)
		{
			base.Spec = GetSpec(path);
			base.Options = ResAcquireOptions.None;
		}

		public ItemResSpec GetSpec(string path)
		{
			ItemResSpec itemResSpec = new ItemResSpec();
			itemResSpec.SetPrefabToLoad(path);
			itemResSpec.DefaultUri = itemResSpec.ResUri;
			return itemResSpec;
		}

		protected override void OnSuccess()
		{
		}
	}
}
