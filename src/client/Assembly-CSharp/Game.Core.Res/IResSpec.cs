using System.Collections.Generic;
using Game.Core.Asset;

namespace Game.Core.Res
{
	public interface IResSpec
	{
		string SpecName { get; }

		int Type { get; }

		bool NeedCheckTrackable { get; }

		string GetUid();

		IList<AssetUri> GetUris();

		ResBuilderBase GetBuilder();

		ResTrackerType GetTrackerType();

		float GetLoadingTimeout();

		float GetLoadingWarningThreshold();
	}
}
