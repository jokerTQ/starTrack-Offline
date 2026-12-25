using Game.Core.Asset;
using Game.Core.Res;

namespace Game.Camping
{
	public sealed class CampingDataResSpec : SimpleResSpecBase
	{
		public override string SpecName => base.ResUri.ToString();

		public override int Type => 22;

		public void SetResUri(AssetUri uri)
		{
			base.ResUri = uri;
		}
	}
}
