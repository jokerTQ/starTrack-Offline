using Game.Core.Event;

namespace Game.Gui.Panel
{
	public sealed class PanelDistrictMapEvent : EventBase
	{
		private object _arg;

		public int DistrictID;

		public int NPC;

		public object Arg
		{
			get
			{
				return _arg;
			}
			set
			{
				_arg = value;
			}
		}

		public PanelDistrictMapEvent(object eventArgs = null)
		{
			_arg = eventArgs;
		}

		public PanelDistrictMapEvent(int districtID, int NPC)
		{
			DistrictID = districtID;
			this.NPC = NPC;
		}
	}
}
