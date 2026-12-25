using System.Collections.Generic;
using Game.Core.Asset;

namespace Game.Core.Res
{
	public abstract class SimpleResSpecBase : ResSpecBase
	{
		public AssetUri ResUri { get; protected set; }

		public AssetUri DefaultUri { get; set; }

		public virtual bool CloneAsset => true;

		public SimpleResSpecBase()
		{
			ResUri = null;
		}

		public override string GetUid()
		{
			if (ResUri == null)
			{
				return string.Empty;
			}
			return ResUri.ToString();
		}

		public override IList<AssetUri> GetUris()
		{
			ResUri.Default = DefaultUri;
			return new AssetUri[1] { ResUri };
		}

		public override ResBuilderBase GetBuilder()
		{
			return new SimpleResBuilder();
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackUntilSceneChanged;
		}
	}
}
