using System;
using System.Collections.Generic;
using Game.Battle.Map;
using Game.Battle.Map.Area;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Battle.TimeLine;
using Game.Common;
using Game.Core.Common.FSM;
using UnityEngine;

namespace Game.Battle.SelectStrategy
{
	public abstract class SelectBase
	{
		private const int _MIN_BOARD_INDEX = 0;

		private const int _MAX_BOARD_INDEX = 16;

		private const float _ROTATE_RADIAN = 0.1484f;

		private const float _QUARTER_CIRCLE_RADIAN = (float)Math.PI / 2f;

		protected MapManager _mapManager;

		protected TimeLineManager _timeLineMng;

		protected TeamCtrl _teamCtrl;

		protected BattleUnitManager _unitManager;

		private StateUserData UserData { get; set; }

		protected BattleUnit NowUnit => _timeLineMng.GetFirst;

		public BattleRoleProperty NowProperty => NowUnit.Property;

		public SkillInfo NowSkill => NowUnit.CurrSelectSkill;

		public SelectBase(StateUserData userData)
		{
			UserData = userData;
			_mapManager = UserData.Get<MapManager>("MapManager");
			_timeLineMng = UserData.Get<TimeLineManager>("TimeLineManager");
			_teamCtrl = UserData.Get<TeamCtrl>("TeamCtrl");
			_unitManager = UserData.Get<BattleUnitManager>("UnitManager");
		}

		public SelectAnswer GetAnser()
		{
			return OnGetAnser();
		}

		protected abstract SelectAnswer OnGetAnser();

		protected List<MapTile> GetUnitsTiles(params BattleUnit[] units)
		{
			return GetUnitsTiles(new List<BattleUnit>(units));
		}

		protected List<MapTile> GetUnitsTiles(List<BattleUnit> units)
		{
			List<MapTile> list = new List<MapTile>();
			for (int i = 0; i < units.Count; i++)
			{
				for (int j = 0; j < units[i].Deployment.BodySize; j++)
				{
					list.Add(_mapManager.GetTile(units[i].Deployment.GetBodyLoc(j)));
				}
			}
			return list;
		}

		protected MapTile GetClosestBestTile()
		{
			return _mapManager.GetTile(NowUnit.AreaPoint);
		}

		protected MapTile GetClosestBestTile(List<MapTile> tiles)
		{
			MapTile tile = _mapManager.GetTile(NowUnit.AreaPoint);
			if (NowSkill.TargetInfo.CastEnemy)
			{
				return GetBestTarget(tiles, EnTeam.Enemy);
			}
			return GetBestTarget(tiles, EnTeam.Player);
		}

		protected MapTile GetClosestTile(List<BattleUnit> units)
		{
			List<MapTile> list = new List<MapTile>();
			for (int i = 0; i < units.Count; i++)
			{
				list.Add(_mapManager.GetTile(units[i].AreaPoint));
			}
			return GetClosestTile(list);
		}

		private MapTile GetClosestTile(List<MapTile> tiles)
		{
			float num = float.MaxValue;
			MapTile result = null;
			for (int i = 0; i < tiles.Count; i++)
			{
				float num2 = Point.Distance(NowUnit.AreaPoint, tiles[i].Data.Point);
				if (num2 < num)
				{
					num = num2;
					result = tiles[i];
				}
			}
			return result;
		}

		private MapTile GetBestTarget(List<MapTile> tiles, EnTeam teamType)
		{
			MapTile result = _mapManager.GetTile(NowUnit.AreaPoint);
			if (NowSkill.TargetInfo.Shape == EnShape.Circle)
			{
				if (NowSkill.TargetInfo.Area == EnArea.FullMap)
				{
					return result;
				}
				result = GetCircleTypeBestTarget(tiles, teamType);
			}
			else if (NowSkill.TargetInfo.Shape == EnShape.Rectangle)
			{
				result = GetRectangleTypeBestTarget(tiles, EnTeam.Enemy);
			}
			return result;
		}

		private MapTile GetCircleTypeBestTarget(List<MapTile> tiles, EnTeam teamType)
		{
			List<BattleUnit> units = _unitManager.Units;
			MapTile result = _mapManager.GetTile(NowUnit.AreaPoint);
			if (NowSkill.TargetInfo.Area < EnArea.Circle0 || NowSkill.TargetInfo.Area > EnArea.Circle6)
			{
				return result;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = int.MaxValue;
			SkillAreaData areaData = SkillAreaSpec.GetAreaData(NowSkill.TargetInfo.Area);
			MapCircleArea mapCircleArea = null;
			for (int i = 0; i < tiles.Count; i++)
			{
				if (mapCircleArea == null)
				{
					mapCircleArea = new MapCircleArea(tiles[i].AreaPoint, areaData.Size);
				}
				else
				{
					mapCircleArea.Set(tiles[i].AreaPoint, areaData.Size);
				}
				for (int j = 0; j < units.Count; j++)
				{
					if (units[j].GameTeam == teamType && mapCircleArea.Contains(units[j].AreaPoint))
					{
						num++;
					}
				}
				num3 = Point.DistanceSecPower(tiles[i].AreaPoint, NowUnit.AreaPoint);
				if (num > num2)
				{
					num2 = num;
					num4 = num3;
					result = tiles[i];
				}
				else if (num2 > 0 && num == num2 && num3 < num4)
				{
					num4 = num3;
					result = tiles[i];
				}
				if (BR.GDeveLogBattle)
				{
					Debug.Log("= count:" + num + ", point:" + tiles[i].ToString());
				}
				num = 0;
			}
			return result;
		}

		private MapTile GetRectangleTypeBestTarget(List<MapTile> tiles, EnTeam teamType)
		{
			List<BattleUnit> units = _unitManager.Units;
			List<Point> list = new List<Point>();
			MapTile tile = _mapManager.GetTile(NowUnit.AreaPoint);
			if (NowSkill.TargetInfo.Area < EnArea.Rectangle1 || NowSkill.TargetInfo.Area > EnArea.Rectangle8)
			{
				return tile;
			}
			for (int i = 0; i < units.Count; i++)
			{
				if (units[i].GameTeam == teamType)
				{
					GetRectangleSkillCheckPoint(units[i], list);
				}
			}
			if (BR.GDeveLogBattle)
			{
				Debug.Log("------tempCheckPointList count:" + list.Count);
			}
			Point p = CheckRectangleSkillMaxHitTarget(list, teamType);
			return _mapManager.GetTile(p);
		}

		private void AddPointIFNotExist(List<Point> tempCheckPointList, Point newPoint)
		{
			if (tempCheckPointList != null && !tempCheckPointList.Contains(newPoint))
			{
				tempCheckPointList.Add(newPoint);
			}
		}

		private void GetRectangleSkillCheckPoint(BattleUnit unit, List<Point> tempCheckPointList)
		{
			Point areaPoint = NowUnit.AreaPoint;
			Point areaPoint2 = unit.AreaPoint;
			AddPointIFNotExist(tempCheckPointList, areaPoint2);
			SkillAreaData areaData = SkillAreaSpec.GetAreaData(NowSkill.TargetInfo.Area);
			float num = 0f;
			for (int i = 1; (float)i < areaData.Size; i++)
			{
				num = 0.1484f * (float)i;
				if (num > (float)Math.PI / 2f)
				{
					break;
				}
				Point point = Point.Rotate(areaPoint, areaPoint2, num);
				Point point2 = Point.Rotate(areaPoint, areaPoint2, 0f - num);
				point.x = Mathf.Clamp(point.x, 0, 16);
				point.y = Mathf.Clamp(point.y, 0, 16);
				point2.x = Mathf.Clamp(point2.x, 0, 16);
				point2.y = Mathf.Clamp(point2.y, 0, 16);
				AddPointIFNotExist(tempCheckPointList, point);
				AddPointIFNotExist(tempCheckPointList, point2);
			}
		}

		private Point CheckRectangleSkillMaxHitTarget(List<Point> pointList, EnTeam teamType)
		{
			List<BattleUnit> units = _unitManager.Units;
			Point areaPoint = NowUnit.AreaPoint;
			Point result = areaPoint;
			int num = 0;
			int num2 = 0;
			SkillAreaData areaData = SkillAreaSpec.GetAreaData(NowSkill.TargetInfo.Area);
			MapRectangleArea mapRectangleArea = null;
			for (int i = 0; i < pointList.Count; i++)
			{
				if (mapRectangleArea == null)
				{
					mapRectangleArea = new MapRectangleArea(areaPoint, pointList[i], float.MaxValue, areaData.Size);
				}
				else
				{
					mapRectangleArea.Set(areaPoint, pointList[i], float.MaxValue, areaData.Size);
				}
				for (int j = 0; j < units.Count; j++)
				{
					if (units[j].GameTeam == teamType && mapRectangleArea.Contains(units[j]))
					{
						num++;
					}
				}
				if (BR.GDeveLogBattle)
				{
					Debug.Log("check point:" + pointList[i].ToString() + ", hit count = " + num);
				}
				if (num > num2)
				{
					num2 = num;
					result = pointList[i];
				}
				num = 0;
			}
			return result;
		}

		protected List<BattleUnit> GetUnselectUnit(params BattleUnit[] units)
		{
			return GetUnselectUnit(new List<BattleUnit>(units));
		}

		protected List<BattleUnit> GetUnselectUnit(List<BattleUnit> selects)
		{
			List<BattleUnit> units = _unitManager.Units;
			units.Remove(NowUnit);
			for (int i = 0; i < selects.Count; i++)
			{
				if (units.Contains(selects[i]))
				{
					units.Remove(selects[i]);
				}
			}
			return units;
		}
	}
}
