namespace BiliSdk
{
	public class PlatformGame
	{
		private static GameInterface _gameInterface;

		public static GameInterface game()
		{
			if (_gameInterface == null)
			{
				_gameInterface = new GameInterfaceImplAndroid();
			}
			return _gameInterface;
		}
	}
}
