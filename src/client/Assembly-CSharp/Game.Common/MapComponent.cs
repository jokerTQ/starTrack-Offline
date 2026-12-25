namespace Game.Common
{
	public abstract class MapComponent
	{
		public virtual void Init(MapComponent component)
		{
		}

		public virtual MapComponent GetMapComponent()
		{
			return this;
		}

		public virtual T GetMapComponent<T>() where T : MapComponent
		{
			return (T)GetMapComponent();
		}
	}
}
