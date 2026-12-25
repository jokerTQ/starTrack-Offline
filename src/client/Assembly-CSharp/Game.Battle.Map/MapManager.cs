using System.Collections.Generic;
using Game.Battle.Map.Area;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Common;
using Game.Common.Role;
using UnityEngine;

namespace Game.Battle.Map
{
	public class MapManager : MonoBehaviour
	{
		public GameObject _mapPlanePrf;

		public GameObject _mapRange;

		private MapTile[,] _mapTiles;

		private float _tileSize;

		private BattleMovableCtrl _moveCtrl;

		private BattleViewableCtrl _viewCtrl;

		private BattleAttackableCtrl _attackCtrl;

		public Point MapSize { get; private set; }

		public Vector3 Center => Map.transform.position;

		public MapTile CurrDrag { get; set; }

		private GameObject Map { get; set; }

		private void OnDestroy()
		{
			_moveCtrl = null;
			_viewCtrl = null;
			_attackCtrl = null;
			if (_mapTiles != null && _mapTiles.Length > 0 && MapSize != null)
			{
				MapTile mapTile = null;
				for (int i = 0; i < MapSize.x; i++)
				{
					for (int j = 0; j < MapSize.y; j++)
					{
						mapTile = _mapTiles[i, j];
						if ((bool)mapTile)
						{
							mapTile.Data.Dispose();
							mapTile.KillMyGameObj();
						}
					}
				}
				_mapTiles = null;
			}
			MapSize = null;
			_mapPlanePrf = null;
			_mapRange = null;
		}

		public void CreateMap(Point mapSize, GameObject parent)
		{
			MapSize = mapSize;
			_tileSize = _mapPlanePrf.transform.localScale.x;
			Map = new GameObject("Battle Map");
			Map.transform.parent = parent.transform;
			if ((bool)_mapRange)
			{
				_mapRange.transform.parent = Map.transform;
			}
			Map.isStatic = true;
			MapData[,] datas = BuildMapPlane(mapSize);
			_moveCtrl = new BattleMovableCtrl(mapSize, datas);
			_viewCtrl = new BattleViewableCtrl(mapSize, _mapTiles);
			_attackCtrl = new BattleAttackableCtrl(_mapTiles);
		}

		public MapTile GetTile(Point p)
		{
			if (p == null)
			{
				return null;
			}
			return _mapTiles[p.x, p.y];
		}

		public bool CheckInSide(Point p)
		{
			if (p.x < 0 || p.y < 0 || p.x >= MapSize.x || p.y >= MapSize.y)
			{
				return false;
			}
			return true;
		}

		public Vector3 GetTilePosition(Point p)
		{
			if (!CheckInSide(p))
			{
				return default(Vector3);
			}
			return _mapTiles[p.x, p.y].transform.position;
		}

		public void MapShow(bool isShow)
		{
			if (isShow)
			{
				for (int i = 0; i < MapSize.x; i++)
				{
					for (int j = 0; j < MapSize.y; j++)
					{
						_mapTiles[i, j].Show();
					}
				}
			}
			else
			{
				for (int k = 0; k < MapSize.x; k++)
				{
					for (int l = 0; l < MapSize.y; l++)
					{
						_mapTiles[k, l].BeNormal();
						_mapTiles[k, l].Hide();
					}
				}
			}
			if ((bool)_mapRange)
			{
				_mapRange.SetGoActive(isShow);
			}
		}

		public void SetUnitToMap(BattleUnit unit)
		{
			_moveCtrl.SetUnitToMap(unit);
		}

		public void PickUnitFromMap(BattleUnit unit)
		{
			_moveCtrl.PickUnitFromMap(unit);
		}

		public void MoveUnit(BattleUnit unit, Point to)
		{
			if (CheckInSide(to))
			{
				_moveCtrl.MoveUnit(unit, to);
			}
		}

		public void ShowMoveRange(BattleUnit unit)
		{
			_viewCtrl.ShowMoveRange(unit.Deployment, unit.Property.Mov);
		}

		public bool IsValidToMove(MapTile tile)
		{
			return _viewCtrl.IsValidSelection(tile.Data.Point);
		}

		public void HideValidRange()
		{
			_viewCtrl.HideValidRange();
			_attackCtrl.HideValidRange();
		}

		public void ShowAttackTarget(List<BattleUnit> targets)
		{
			List<UnitBase> list = new List<UnitBase>();
			for (int i = 0; i < targets.Count; i++)
			{
				list.Add(targets[i]);
			}
			_attackCtrl.ShowAttackTarget(list);
		}

		public BattleUnit GetCloser(BattleUnit unit)
		{
			return _attackCtrl.GetCloser(unit.Deployment.Center);
		}

		public bool IsValidToAttack(MapTile tile)
		{
			return _attackCtrl.IsValidSelection(tile.Data.Point);
		}

		public bool Moveable(BattleUnit unit, float range)
		{
			return _viewCtrl.GetMoveRange(unit.Deployment, range).Count > 1;
		}

		public List<MapTile> GetMoveRange(BattleUnit unit, float range)
		{
			return _viewCtrl.GetMoveRange(unit.Deployment, range);
		}

		public AttackData GetMovePath(BattleUnit unit, Point to)
		{
			PickUnitFromMap(unit);
			AStarResult movePath = _moveCtrl.GetMovePath2(unit.Deployment, to, unit.Property.Mov);
			SetUnitToMap(unit);
			PathCutterResult pathCutterResult = PathCutter.CutPath(movePath, unit.Property.Mov);
			List<Vector3> v3Path = GetV3Path(pathCutterResult.path);
			return new AttackData(pathCutterResult.isFinish, v3Path, pathCutterResult.lastPos);
		}

		public AttackData GetAttackPath(BattleUnit unit, BattleUnit target, float attackRange)
		{
			PickUnitFromMap(unit);
			AStarResult attackPath = _moveCtrl.GetAttackPath2(unit.Deployment, target.Deployment, attackRange, unit.Property.Mov);
			SetUnitToMap(unit);
			PathCutterResult pathCutterResult = PathCutter.CutPath(attackPath, unit.Property.Mov);
			List<Vector3> v3Path = GetV3Path(pathCutterResult.path);
			return new AttackData(pathCutterResult.isFinish, v3Path, pathCutterResult.lastPos);
		}

		public AttackData GetAttackPath(BattleUnit unit, Point to, float attackRange)
		{
			PickUnitFromMap(unit);
			AStarResult attackPath = _moveCtrl.GetAttackPath2(unit.Deployment, to, attackRange, unit.Property.Mov);
			SetUnitToMap(unit);
			PathCutterResult pathCutterResult = PathCutter.CutPath(attackPath, unit.Property.Mov);
			List<Vector3> v3Path = GetV3Path(pathCutterResult.path);
			return new AttackData(pathCutterResult.isFinish, v3Path, pathCutterResult.lastPos);
		}

		public List<BattleUnit> FilterUnitsOutsideAttackArea(IEnumerable<BattleUnit> units, EnArea area, BattleUnit caster, Point target)
		{
			List<BattleUnit> list = new List<BattleUnit>();
			MapAreaBase mapAreaBase = CreateMapArea(area, caster, target);
			IEnumerator<BattleUnit> enumerator = units.GetEnumerator();
			BattleUnit battleUnit = null;
			while (enumerator.MoveNext())
			{
				battleUnit = enumerator.Current;
				MapTile tile = GetTile(battleUnit.Deployment.Center);
				if (!(tile == null) && tile.Data != null && tile.Data.HasUnit(battleUnit) && mapAreaBase != null && mapAreaBase.Contains(battleUnit))
				{
					list.Add(battleUnit);
				}
			}
			enumerator.Dispose();
			return list;
		}

		private List<Vector3> GetV3Path(IList<Point> path)
		{
			List<Vector3> list = new List<Vector3>();
			for (int i = 0; i < path.Count; i++)
			{
				list.Add(GetTilePosition(path[i]));
			}
			return list;
		}

		private MapData[,] BuildMapPlane(Point mapSize)
		{
			_mapTiles = new MapTile[mapSize.x, mapSize.y];
			MapData[,] array = new MapData[mapSize.x, mapSize.y];
			float num = _tileSize * 0.5f;
			float num2 = _tileSize * 0.5f;
			for (int i = 0; i < mapSize.x; i++)
			{
				for (int j = 0; j < mapSize.y; j++)
				{
					GameObject gameObject = (GameObject)Object.Instantiate(_mapPlanePrf, new Vector3(((float)i - (float)mapSize.x / 2f) * _tileSize + num, 0f, ((float)j - (float)mapSize.y / 2f) * _tileSize + num2), _mapPlanePrf.transform.rotation);
					_mapTiles[i, j] = gameObject.GetComponent<MapTile>();
					array[i, j] = new MapData(new Point(i, j));
					_mapTiles[i, j].Data = array[i, j];
					gameObject.transform.parent = Map.transform;
				}
			}
			return array;
		}

		private MapAreaBase CreateMapArea(EnArea area, BattleUnit caster, Point target)
		{
			SkillAreaData areaData = SkillAreaSpec.GetAreaData(area);
			switch (areaData.EnShape)
			{
			case EnShape.Circle:
				return new MapCircleArea(target, areaData.Size);
			case EnShape.Rectangle:
				return new MapRectangleArea(caster.Deployment.Center, target, float.MaxValue, areaData.Size);
			default:
				return null;
			}
		}
	}
}
