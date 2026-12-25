using Game.Core.Event;

namespace Game.Avg.Event
{
	public sealed class AvgEvent : EventBase
	{
		private int _avgID;

		private int _eventID;

		private BgmStatusType _bgmStatus;

		public int AvgID => _avgID;

		public int EventID => _eventID;

		public BgmStatusType IsBgmCrossScene => _bgmStatus;

		public AvgEvent()
		{
			_avgID = _eventID;
		}

		public AvgEvent(int avgID, int eventID, BgmStatusType bgmStatus)
		{
			_avgID = avgID;
			_eventID = eventID;
			_bgmStatus = bgmStatus;
		}
	}
}
