namespace Dungeon2
{
	public interface IDataConverter
	{
		void StartParse(string v, string seps = "=");

		object Get();

		void Reset();
	}
}
