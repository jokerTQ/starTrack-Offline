using System.Collections.Generic;
using Game.Gui.Panel.Dungeon.Request;

namespace Game.Gui.Panel.Dungeon.Layer
{
	public class UnitDrawer : BaseDrawer
	{
		private List<int> _indexs;

		public UnitDrawer(MapInfoCollector updater, int mapSize)
			: base(updater, mapSize)
		{
			_indexs = new List<int>();
		}

		protected override void OnInit()
		{
		}

		public override string GetTextureName()
		{
			return "_MainTex2";
		}

		public override void Update()
		{
			_indexs = MapInfoCollector.OnDraw(0, 0, mapSize, MapDrawType.Unit, this, _indexs);
		}

		public override void Destroy()
		{
			_indexs = null;
		}
	}
}
