namespace Game.Common
{
	public class DijkstraMap : MapBase
	{
		public DijkstraMap(int width, int height)
			: base(width, height)
		{
		}

		public override MapNodeDecorator CreateMapNode(int posX, int posY)
		{
			return new SimpleNode(posX, posY, new DijkstraNodeSetting());
		}
	}
}
