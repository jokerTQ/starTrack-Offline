namespace Game.Design
{
	public class AvgReplayData
	{
		public int AvgId { get; private set; }

		public string AvgName { get; private set; }

		public string AvgInfo { get; private set; }

		public AvgReplayData(int avgId, string avgName, string avgInfo)
		{
			AvgId = avgId;
			AvgName = avgName;
			AvgInfo = avgInfo;
		}
	}
}
