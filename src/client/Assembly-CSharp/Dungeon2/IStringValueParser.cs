namespace Dungeon2
{
	public interface IStringValueParser<T>
	{
		T Parse(string value);
	}
}
