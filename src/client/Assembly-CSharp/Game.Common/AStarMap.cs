namespace Game.Common
{
	public class AStarMap : CommonMapBase
	{
		public AStarMap(int width, int height)
			: base(width, height)
		{
		}

		public AStarMap(int width, int height, MapComponent[,] nodeSettings)
			: base(width, height, nodeSettings)
		{
		}

		public override MapNodeDecorator CreateMapNode(int posX, int posY)
		{
			return new AStarNode(posX, posY);
		}
	}
}
