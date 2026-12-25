using System.Collections.Generic;
using Game.Gui.Component.Common.FloatingText;

namespace Game.Battle.Fx
{
	public class FxSet
	{
		public List<FTData> FTDatas = new List<FTData>();

		public FxSet()
		{
		}

		public FxSet(FTData data)
		{
			AddFTData(data);
		}

		public void AddFTData(FTData data)
		{
			FTDatas.Add(data);
		}
	}
}
