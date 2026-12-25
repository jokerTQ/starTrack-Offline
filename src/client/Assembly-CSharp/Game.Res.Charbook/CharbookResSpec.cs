using Game.Core.Asset;
using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Charbook
{
	public sealed class CharbookResSpec : SimpleResSpecBase
	{
		public Transform objParent;

		public override string SpecName => base.ResUri.ToString();

		public override int Type => 23;

		public CharbookResSpec(string folder, string name)
		{
			base.ResUri = ResUtil.ToAssetUri("data/charbook", folder, name, AssetType.PREFAB, string.Empty);
		}

		public override ResBuilderBase GetBuilder()
		{
			return new CharbookResBuilder();
		}

		public override ResTrackerType GetTrackerType()
		{
			return ResTrackerType.TrackUntilGameObjectDestroyed;
		}
	}
}
