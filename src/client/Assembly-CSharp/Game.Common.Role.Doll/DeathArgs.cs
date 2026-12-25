using System;
using System.Collections.Generic;
using Game.Battle.Role;
using Game.Battle.Skill.Cinematic;
using UnityEngine;

namespace Game.Common.Role.Doll
{
	public class DeathArgs : DollBehaviourArgs
	{
		private List<BattleUnit> _units = new List<BattleUnit>();

		private Dictionary<BattleUnit, BscDirector> _lookupTable = new Dictionary<BattleUnit, BscDirector>();

		public bool IsLast;

		public Action OnPlayEnd;

		public Vector3 CameraCenter
		{
			get
			{
				if (_units.Count == 1)
				{
					return _units[0].DollPos;
				}
				Vector3 zero = Vector3.zero;
				for (int i = 0; i < DeathLength; i++)
				{
					zero += _units[i].DollPos;
				}
				return zero / DeathLength;
			}
		}

		public int DeathLength => _units.Count;

		public void AddDeathUnit(BattleUnit unit, BscDirector director)
		{
			if (!_lookupTable.ContainsKey(unit))
			{
				BscDirector bscDirector = director.Clone();
				bscDirector.transform.SetParent(director.transform.parent, worldPositionStays: false);
				_lookupTable.Add(unit, bscDirector);
				_units.Add(unit);
			}
		}

		public void AddDeathUnit(BattleUnit unit)
		{
			_units.Add(unit);
		}

		public BattleUnit GetUnit(int index)
		{
			if (index >= _units.Count)
			{
				return null;
			}
			return _units[index];
		}

		public BattleUnit GetUnit(BscDirector director)
		{
			using (Dictionary<BattleUnit, BscDirector>.Enumerator enumerator = _lookupTable.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value == director)
					{
						return enumerator.Current.Key;
					}
				}
			}
			return null;
		}

		public BscDirector GetDirector(BattleUnit unit)
		{
			BscDirector value = null;
			if (!_lookupTable.TryGetValue(unit, out value))
			{
				return null;
			}
			return value;
		}
	}
}
