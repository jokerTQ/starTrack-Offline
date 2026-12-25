using System.Collections.Generic;
using Game.Battle.Role;
using Game.Core.Common.FSM;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill
{
	public class SkillAreaCtrl
	{
		private class AreaCatcher
		{
			private Dictionary<BattleUnit, SkillArea> _pool = new Dictionary<BattleUnit, SkillArea>();

			public Dictionary<BattleUnit, SkillArea> Pool => _pool;

			public void Catch(SkillArea area)
			{
				if (!_pool.ContainsKey(area.Spec.Caster))
				{
					_pool.Add(area.Spec.Caster, area);
				}
			}

			public SkillArea Get(BattleUnit unit)
			{
				SkillArea value = null;
				if (!_pool.TryGetValue(unit, out value))
				{
					return null;
				}
				return value;
			}

			public bool Has(BattleUnit unit)
			{
				return _pool.ContainsKey(unit);
			}

			public SkillArea PopArea(BattleUnit unit)
			{
				SkillArea value = null;
				if (!_pool.TryGetValue(unit, out value))
				{
					return null;
				}
				_pool.Remove(unit);
				return value;
			}

			public void Remove(SkillArea area)
			{
				if (_pool.ContainsKey(area.Spec.Caster))
				{
					_pool.Remove(area.Spec.Caster);
				}
			}
		}

		public SkillArea CurrentArea { get; private set; }

		private AreaCatcher Catcher { get; set; }

		private Vector3 MapCenter { get; set; }

		private GameObject Circle { get; set; }

		private GameObject Rectangle { get; set; }

		private Transform Parent { get; set; }

		public SkillAreaCtrl(GameObject parent, GameObject circlePrf, GameObject rectanglePrf, Vector3 mapCenter)
		{
			Parent = parent.transform;
			Circle = circlePrf;
			Rectangle = rectanglePrf;
			MapCenter = mapCenter;
			Catcher = new AreaCatcher();
		}

		public void CreateArea(StateUserData userData, SkillAreaSpec areaSpec)
		{
			CurrentArea = OnCreateArea(userData, areaSpec);
		}

		public void GetSpellArea(BattleUnit unit)
		{
			CurrentArea = Catcher.PopArea(unit);
		}

		public void RemoveCurrArea()
		{
			if (!(CurrentArea == null))
			{
				Object.Destroy(CurrentArea.gameObject);
				CurrentArea = null;
			}
		}

		public void HideCurrArea()
		{
			if (!(CurrentArea == null))
			{
				CurrentArea.Hide();
			}
		}

		public void RemoveArea(BattleUnit unit)
		{
			SkillArea skillArea = Catcher.PopArea(unit);
			if (skillArea != null)
			{
				Object.Destroy(skillArea.gameObject);
			}
			unit.RemoveSpellFx();
		}

		public void UpdateAreaTarget(List<BattleUnit> units)
		{
			for (int i = 0; i < units.Count; i++)
			{
				BattleUnit battleUnit = units[i];
				if (!battleUnit.IsSpell)
				{
					continue;
				}
				if (battleUnit.Property.Data.spellingInfo == null)
				{
					RemoveArea(battleUnit);
				}
				else if (battleUnit.Property.Data.spellingInfo.targetPoint == null)
				{
					SkillArea skillArea = Catcher.Get(battleUnit);
					if (!(skillArea == null))
					{
						skillArea.Target = FindOrderUnit(units, battleUnit.Property.Data.spellingInfo.targetBattleOrder);
					}
				}
			}
		}

		public void KeepArea()
		{
			Catcher.Catch(CurrentArea);
			CurrentArea = null;
		}

		private SkillArea OnCreateArea(StateUserData userData, SkillAreaSpec areaSpec)
		{
			if (areaSpec.EnArea == EnArea.None || areaSpec.EnShape == EnShape.None)
			{
				return null;
			}
			GameObject gameObject = null;
			GameObject shapeObject = GetShapeObject(areaSpec.EnShape);
			SkillArea skillArea = null;
			if (areaSpec.EnArea == EnArea.FullMap)
			{
				areaSpec.StartPos = MapCenter;
			}
			gameObject = (GameObject)Object.Instantiate(shapeObject, areaSpec.StartPos, shapeObject.transform.rotation);
			gameObject.transform.localScale = areaSpec.Scale;
			gameObject.transform.parent = Parent;
			skillArea = gameObject.AddComponent<SkillArea>();
			skillArea.SetUpSpec(userData, areaSpec);
			return skillArea;
		}

		private GameObject GetShapeObject(EnShape shape)
		{
			switch (shape)
			{
			case EnShape.Circle:
				return Circle;
			case EnShape.Rectangle:
				return Rectangle;
			default:
				return null;
			}
		}

		private BattleUnit FindOrderUnit(List<BattleUnit> units, int order)
		{
			for (int i = 0; i < units.Count; i++)
			{
				if (units[i].Property.Order == order)
				{
					return units[i];
				}
			}
			Log.Error("null target of Order: " + order);
			return null;
		}
	}
}
