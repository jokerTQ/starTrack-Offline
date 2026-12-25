using Game.Common;
using Game.Gui.Panel.Dungeon.Request;

namespace Game.Gui.Panel.Dungeon.Layer
{
	public class DefaultDrawer : BaseDrawer
	{
		private Point _beginPos;

		private Point _mapCenter;

		public DefaultDrawer(MapInfoCollector updater, int mapSize)
			: base(updater, mapSize)
		{
			_beginPos = new Point(0, 0);
		}

		protected override void OnInit()
		{
			int num = (mapSize - 1) / 2;
			_mapCenter = new Point(num, num);
		}

		public override string GetTextureName()
		{
			return "_MainTex";
		}

		public override void Update()
		{
			_beginPos.SetPoint(MapInfoCollector.Target.x - _mapCenter.x, MapInfoCollector.Target.y - _mapCenter.y);
			MapInfoCollector.OnDraw(_beginPos.x, _beginPos.y, mapSize, MapDrawType.Default, this, null);
		}

		public override void Destroy()
		{
			_beginPos = null;
			_mapCenter = null;
		}
	}
}
