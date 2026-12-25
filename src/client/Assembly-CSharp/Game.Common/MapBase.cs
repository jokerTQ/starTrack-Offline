namespace Game.Common
{
	public abstract class MapBase
	{
		private MapNodeDecorator[,] _maps;

		public int Width { get; private set; }

		public int Height { get; private set; }

		public MapNodeDecorator[,] NodeMap => _maps;

		public MapBase(int width, int height)
		{
			Width = width;
			Height = height;
			_maps = new MapNodeDecorator[width, height];
		}

		public MapNodeDecorator GetNode(int x, int y)
		{
			if (_maps[x, y] == null && !IsOverflow(x, y))
			{
				_maps[x, y] = CreateMapNode(x, y);
			}
			return _maps[x, y];
		}

		public bool IsOverflow(int x, int y)
		{
			return RangeTool.IsOverflow(x, Width) || RangeTool.IsOverflow(y, Height);
		}

		public abstract MapNodeDecorator CreateMapNode(int posX, int posY);
	}
}
