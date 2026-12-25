namespace Game.Gui.Panel.Orbment.State
{
	public abstract class PanelStateBase
	{
		public bool IsUpdatePaused { get; set; }

		public bool IsWaitingForReply { get; set; }

		public PanelStateBase()
		{
			IsUpdatePaused = false;
			IsWaitingForReply = false;
		}
	}
}
