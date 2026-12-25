namespace Dungeon2
{
	public interface IMemberContainer : IDollContainer
	{
		IDollContainer GetFrontMember();

		IDollContainer GetBackMember();

		IDollContainer GetCaptain();
	}
}
