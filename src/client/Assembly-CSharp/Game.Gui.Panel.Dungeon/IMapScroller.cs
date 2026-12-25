using Game.Gui.Panel.Dungeon.Request;

namespace Game.Gui.Panel.Dungeon
{
	internal interface IMapScroller
	{
		void SetMapInfo(MapInfoCollector collector);

		void Update();
	}
}
