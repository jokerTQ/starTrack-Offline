using System.Collections.Generic;
using Game.Core.Asset;

namespace Game.Core.Res
{
	public abstract class ResSpecBase : IResSpec
	{
		public abstract string SpecName { get; }

		public abstract int Type { get; }

		public virtual bool NeedCheckTrackable => true;

		public abstract string GetUid();

		public abstract IList<AssetUri> GetUris();

		public abstract ResBuilderBase GetBuilder();

		public virtual ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackUntilSceneChanged;
		}

		public virtual float GetLoadingTimeout()
		{
			return 0f;
		}

		public virtual float GetLoadingWarningThreshold()
		{
			return 60f;
		}

		public override string ToString()
		{
			return $"[{GetType()}, {GetUid()}]";
		}
	}
}
