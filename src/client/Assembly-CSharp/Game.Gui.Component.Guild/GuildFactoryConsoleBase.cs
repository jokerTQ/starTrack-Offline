using Game.Player.Guild;

namespace Game.Gui.Component.Guild
{
	public interface GuildFactoryConsoleBase
	{
		void Init();

		void Refresh();

		void SetDefaultValue();

		void SettingInfo(int key, GuildBuild build, ref BuildInfo info);
	}
}
