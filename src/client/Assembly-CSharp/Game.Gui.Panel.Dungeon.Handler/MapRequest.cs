namespace Game.Gui.Panel.Dungeon.Handler
{
	public class MapRequest
	{
		public MapUnit Target { get; set; }

		public int Index { get; set; }

		public MapDrawType Layer { get; set; }

		public PointType DrawType { get; set; }
	}
}
