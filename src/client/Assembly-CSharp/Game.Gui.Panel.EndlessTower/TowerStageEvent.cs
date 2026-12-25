using Game.Core.Event;

namespace Game.Gui.Panel.EndlessTower
{
	public sealed class TowerStageEvent : EventBase
	{
		public TowerStageInfo Info { get; private set; }

		public TowerStageEvent(TowerStageInfo info)
		{
			Info = info;
		}
	}
}
