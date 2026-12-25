namespace Game.Common
{
	public interface IMovableMap
	{
		bool this[int x, int y] { get; }
	}
}
