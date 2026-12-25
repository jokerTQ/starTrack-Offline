namespace Game.Common.Setting
{
	public class SettingChangedEventArgs
	{
		public SettingType Type { get; set; }

		public string Key { get; set; }
	}
}
