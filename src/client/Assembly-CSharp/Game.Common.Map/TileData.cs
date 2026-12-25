using System;
using System.Collections.Generic;
using Game.Common.Role;

namespace Game.Common.Map
{
	[Serializable]
	public abstract class TileData : IDisposable
	{
		protected List<UnitBase> _units;

		protected NodeSetting _nodeSetting;

		public string ID { get; private set; }

		public Point Point { get; protected set; }

		public INodeSetting Movable => _nodeSetting;

		public TileData(Point p)
		{
			Point = p;
			ID = p.ToString();
			_nodeSetting = new NodeSetting(value: true);
			_units = new List<UnitBase>();
		}

		public virtual void Dispose()
		{
			Point = null;
			ID = null;
			_nodeSetting = null;
			if (_units != null && _units.Count > 0)
			{
				_units.Clear();
			}
			_units = null;
		}

		public bool HasUnit(UnitBase unit)
		{
			return unit != null && _units.Contains(unit);
		}

		public void AddUnit(UnitBase unit)
		{
			if (unit != null && !_units.Contains(unit))
			{
				OnAddUnit(unit);
			}
		}

		public void RemoveUnit(UnitBase unit)
		{
			if (unit != null && _units.Contains(unit))
			{
				OnRemoveUnit(unit);
			}
		}

		protected abstract void OnAddUnit(UnitBase unit);

		protected abstract void OnRemoveUnit(UnitBase unit);
	}
}
