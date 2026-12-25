using System.Collections.Generic;
using Game.Common;
using Game.Common.Map;

namespace Game.Battle.Map
{
	public class BattleViewableCtrl : MapViewableCtrl<MapTile>
	{
		private IList<Point> _viewRanges;

		public BattleViewableCtrl(Point mapSize, MapTile[,] tiles)
			: base(mapSize, tiles, AlgorithmKind.SpreadFromCenter)
		{
			_viewRanges = new List<Point>();
		}

		~BattleViewableCtrl()
		{
			if (_viewRanges != null && _viewRanges.Count > 0)
			{
				_viewRanges.Clear();
			}
			_viewRanges = null;
		}

		protected override MapComponent[,] OnInitialization(Point mapSize)
		{
			MapComponent[,] array = new MapComponent[mapSize.x, mapSize.y];
			for (int i = 0; i < mapSize.x; i++)
			{
				for (int j = 0; j < mapSize.y; j++)
				{
					array[i, j] = (MapComponent)_tiles[i, j].Data.Movable;
				}
			}
			return array;
		}

		protected override void OnShowMoveRange(RoleDeployment deployment, float range)
		{
			SetDeplomentData(deployment, range);
			_viewRanges = _computeTool.ComputingStart(base.DeploymentData);
			for (int i = 0; i < _viewRanges.Count; i++)
			{
				if (Point.Same(_viewRanges[i], deployment.Center))
				{
					_viewRanges.RemoveAt(i);
				}
			}
			MoveRangeOn();
		}

		public override List<MapTile> GetMoveRange(RoleDeployment deployment, float range)
		{
			SetDeplomentData(deployment, range);
			IList<Point> list = _computeTool.ComputingStart(base.DeploymentData);
			List<MapTile> list2 = new List<MapTile>();
			for (int i = 0; i < list.Count; i++)
			{
				list2.Add(GetTile(list[i]));
			}
			if (!list2.Contains(GetTile(deployment.Center)))
			{
				list2.Add(GetTile(deployment.Center));
			}
			return list2;
		}

		protected override void OnHideValidRange()
		{
			MoveRangeOff();
			_viewRanges.Clear();
		}

		protected override bool OnIsValidSelection(Point selected)
		{
			for (int i = 0; i < _viewRanges.Count; i++)
			{
				if (Point.Same(_viewRanges[i], selected))
				{
					return true;
				}
			}
			return false;
		}

		private void MoveRangeOn()
		{
			for (int i = 0; i < _viewRanges.Count; i++)
			{
				GetTile(_viewRanges[i]).BeMove();
			}
		}

		private void MoveRangeOff()
		{
			for (int i = 0; i < _viewRanges.Count; i++)
			{
				GetTile(_viewRanges[i]).BeNormal();
			}
		}
	}
}
