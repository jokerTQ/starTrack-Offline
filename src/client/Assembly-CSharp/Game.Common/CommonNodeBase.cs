namespace Game.Common
{
	public abstract class CommonNodeBase : MapNodeDecorator
	{
		private Point _position;

		private MapComponent _setting;

		public Point Position => _position;

		public MapComponent Setting
		{
			get
			{
				return _setting;
			}
			set
			{
				_setting = value;
			}
		}

		public bool Movable
		{
			get
			{
				if (_setting == null)
				{
					return false;
				}
				return ((INodeSetting)_setting).GetEnable();
			}
		}

		public CommonNodeBase(Point pos)
		{
			_position = new Point(pos);
		}

		public CommonNodeBase(int x, int y)
		{
			_position = new Point(x, y);
		}

		public override void Init(MapComponent component)
		{
			base.Init(component);
			_setting = component;
		}
	}
}
