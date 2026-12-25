using Game.Core.Gui.Panel;

namespace Game.Avg
{
	public sealed class AvgPlayCmd
	{
		public int AvgID { get; set; }

		public PanelAnchor Anchor { get; set; }

		public AvgPlayData PlayData { get; set; }

		public AvgPlayCmd(int avgID)
		{
			AvgID = avgID;
		}

		public AvgPlayCmd(int avgID, PanelAnchor anchor)
		{
			AvgID = avgID;
			Anchor = anchor;
		}
	}
}
