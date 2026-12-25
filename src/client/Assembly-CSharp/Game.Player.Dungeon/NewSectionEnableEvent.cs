namespace Game.Player.Dungeon
{
	public class NewSectionEnableEvent
	{
		public int SectionId { get; private set; }

		public NewSectionEnableEvent(int sectionId)
		{
			SectionId = sectionId;
		}
	}
}
