namespace Game.Common
{
	public abstract class MapNodeDecorator : MapComponent
	{
		private MapComponent _setting;

		public MapNodeDecorator()
		{
		}

		public MapNodeDecorator(MapComponent component)
		{
			Init(component);
		}

		public override void Init(MapComponent component)
		{
			_setting = component;
			_setting.Init(component);
		}

		public override MapComponent GetMapComponent()
		{
			return _setting.GetMapComponent();
		}
	}
}
