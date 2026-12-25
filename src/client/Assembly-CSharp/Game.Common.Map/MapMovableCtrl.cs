using System.Collections.Generic;
using Game.Common.Role;

namespace Game.Common.Map
{
	public abstract class MapMovableCtrl
	{
		protected TileData[,] _tileDatas;

		protected MapComputeTool _computeTool;

		private AlgorithmArgument _deploymentData;

		public MapMovableCtrl()
		{
		}

		public MapMovableCtrl(Point mapSize, TileData[,] tiles)
		{
			_tileDatas = tiles;
			MapComponent[,] array = new MapComponent[mapSize.x, mapSize.y];
			for (int i = 0; i < mapSize.x; i++)
			{
				for (int j = 0; j < mapSize.y; j++)
				{
					array[i, j] = (MapComponent)_tileDatas[i, j].Movable;
				}
			}
			_computeTool = new MapComputeTool(mapSize.x, mapSize.y, array);
			_computeTool.SetToolModule(AlgorithmKind.AStarNearGoal);
		}

		~MapMovableCtrl()
		{
			_tileDatas = null;
			_computeTool = null;
			_deploymentData = null;
		}

		public TileData GetTileData(Point p)
		{
			return _tileDatas[p.x, p.y];
		}

		public void SetUnitToMap(UnitBase unit)
		{
			for (int i = 0; i < unit.Deployment.BodySize; i++)
			{
				Point bodyLoc = unit.Deployment.GetBodyLoc(i);
				GetTileData(bodyLoc).AddUnit(unit);
			}
		}

		public void PickUnitFromMap(UnitBase unit)
		{
			for (int i = 0; i < unit.Deployment.BodySize; i++)
			{
				Point bodyLoc = unit.Deployment.GetBodyLoc(i);
				GetTileData(bodyLoc).RemoveUnit(unit);
			}
		}

		public void MoveUnit(UnitBase unit, Point to)
		{
			PickUnitFromMap(unit);
			unit.Deployment.Center = to;
			SetUnitToMap(unit);
		}

		public IList<Point> GetPath(RoleDeployment deployment, Point target, float range)
		{
			SetDeplomentData(deployment, target, range);
			return _computeTool.ComputingStart(_deploymentData);
		}

		private void SetDeplomentData(RoleDeployment deployment, Point target, float range)
		{
			if (_deploymentData == null)
			{
				_deploymentData = new AlgorithmArgument();
			}
			_deploymentData.Deployment = deployment;
			_deploymentData.Target = target;
			_deploymentData.Range = range;
		}
	}
}
