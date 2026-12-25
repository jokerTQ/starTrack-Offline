namespace Game.Common
{
	public class SpreadMap : CommonMapBase
	{
		public SpreadMap(int width, int height)
			: base(width, height)
		{
		}

		public SpreadMap(int width, int height, MapComponent[,] nodeSettings)
			: base(width, height, nodeSettings)
		{
		}

		public override MapNodeDecorator CreateMapNode(int posX, int posY)
		{
			return new SpreadNode(posX, posY);
		}
	}
}
