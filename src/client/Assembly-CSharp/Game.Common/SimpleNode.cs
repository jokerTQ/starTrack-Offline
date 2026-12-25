namespace Game.Common
{
	public class SimpleNode : MapNodeDecorator
	{
		private Point _position;

		public Point Position => _position;

		public MapComponent Setting => GetMapComponent();

		public SimpleNode(int x, int y, MapComponent comp = null)
			: base(comp)
		{
			_position = new Point(x, y);
		}
	}
}
