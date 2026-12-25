using System;
using Game.Battle.Role;
using Game.Common;
using Game.Common.Map;
using Game.Common.Role;

namespace Game.Battle.Map
{
	[Serializable]
	public class MapData : TileData
	{
		public BattleUnit Unit
		{
			get
			{
				if (_units.Count > 0)
				{
					return (BattleUnit)_units[0];
				}
				return null;
			}
		}

		public MapData(Point p)
			: base(p)
		{
		}

		protected override void OnAddUnit(UnitBase unit)
		{
			if (_units.Count <= 1)
			{
				_units.Add(unit);
				_nodeSetting.SetEnable(value: false);
			}
		}

		protected override void OnRemoveUnit(UnitBase unit)
		{
			_units.Remove(unit);
			_nodeSetting.SetEnable(value: true);
		}
	}
}
