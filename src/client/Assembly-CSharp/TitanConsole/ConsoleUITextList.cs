namespace TitanConsole
{
	public class ConsoleUITextList : UITextList
	{
		public void add_and_do_not_rebuild(string text)
		{
			Add(text, updateVisible: false);
		}

		public void force_rebuild()
		{
			Rebuild();
		}
	}
}
