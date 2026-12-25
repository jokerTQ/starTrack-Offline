namespace Game.Gui.Component.Guild
{
	public interface GuildMemberConsoleBase
	{
		int ItemAmount { get; }

		int DataTotally { get; }

		void Init();

		void Refresh();

		void OnSwitchPage(int page);
	}
}
