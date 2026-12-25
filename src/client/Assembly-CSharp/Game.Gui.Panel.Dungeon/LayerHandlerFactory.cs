using System.Collections.Generic;
using Game.Gui.Panel.Dungeon.Layer;
using Game.Gui.Panel.Dungeon.Request;

namespace Game.Gui.Panel.Dungeon
{
	internal class LayerHandlerFactory
	{
		private Dictionary<MapDrawType, BaseDrawer> _caches;

		private MapInfoCollector _mapInfoCollector;

		private int _mapSize;

		public LayerHandlerFactory(MapInfoCollector mapInfoCollector, int mapSize)
		{
			_caches = new Dictionary<MapDrawType, BaseDrawer>(MapDrawTypeComparer.CommInst);
			_mapInfoCollector = mapInfoCollector;
			_mapSize = mapSize;
		}

		public List<BaseDrawer> GetHandlers()
		{
			List<BaseDrawer> list = new List<BaseDrawer>();
			foreach (BaseDrawer value in _caches.Values)
			{
				list.Add(value);
			}
			return list;
		}

		public BaseDrawer GetHandler(MapDrawType key)
		{
			if (!_caches.ContainsKey(key))
			{
				_caches.Add(key, CreateHandler(key));
			}
			return _caches[key];
		}

		private BaseDrawer CreateHandler(MapDrawType key)
		{
			switch (key)
			{
			case MapDrawType.Map:
				return new MapDrawer(_mapInfoCollector, _mapSize);
			case MapDrawType.Unit:
				return new UnitDrawer(_mapInfoCollector, _mapSize);
			case MapDrawType.Default:
				return new DefaultDrawer(_mapInfoCollector, _mapSize);
			default:
				return null;
			}
		}
	}
}
