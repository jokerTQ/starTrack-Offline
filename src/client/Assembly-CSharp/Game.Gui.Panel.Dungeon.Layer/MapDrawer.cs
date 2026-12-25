using Game.Gui.Panel.Dungeon.Request;

namespace Game.Gui.Panel.Dungeon.Layer
{
	public class MapDrawer : BaseDrawer
	{
		public MapDrawer(MapInfoCollector updater, int mapSize)
			: base(updater, mapSize)
		{
		}

		protected override void OnInit()
		{
			MapInfoCollector.OnDraw(0, 0, mapSize, MapDrawType.Map, this, null);
		}

		public override string GetTextureName()
		{
			return "_MainTex";
		}

		public override void Update()
		{
		}

		public override void Destroy()
		{
		}
	}
}
