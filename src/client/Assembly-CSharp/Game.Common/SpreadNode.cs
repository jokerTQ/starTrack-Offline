namespace Game.Common
{
	public class SpreadNode : CommonNodeBase
	{
		private int _markNum;

		public int MarkNumber
		{
			get
			{
				return _markNum;
			}
			set
			{
				_markNum = value;
			}
		}

		public SpreadNode(Point pos)
			: base(pos)
		{
		}

		public SpreadNode(int x, int y)
			: base(x, y)
		{
		}
	}
}
