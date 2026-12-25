using Game.Core.Asset;
using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Exploration
{
	public sealed class ExplorationResSpec : SimpleResSpecBase
	{
		public Transform objParent;

		public override string SpecName => base.ResUri.ToString();

		public override int Type => 28;

		public ExplorationResSpec(string folder, string name)
		{
			base.ResUri = ResUtil.ToAssetUri("data/exploration", folder, name, AssetType.PREFAB, string.Empty);
		}

		public void Dispose()
		{
			objParent = null;
		}

		public override ResBuilderBase GetBuilder()
		{
			return new ExplorationResBuilder();
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackUntilGameObjectDestroyed;
		}
	}
}
