using System.Collections.Generic;
using Game.Battle.Role;
using Game.Common;
using Game.Common.Role;

namespace Game.Battle.Map
{
	public class BattleAttackableCtrl
	{
		private List<Point> _attackTarget;

		private MapTile[,] _tiles;

		public BattleAttackableCtrl(MapTile[,] tiles)
		{
			_tiles = tiles;
			_attackTarget = new List<Point>();
		}

		~BattleAttackableCtrl()
		{
			_tiles = null;
			if (_attackTarget != null && _attackTarget.Count > 0)
			{
				_attackTarget.Clear();
			}
			_attackTarget = null;
		}

		public MapTile GetTile(Point p)
		{
			if (p == null)
			{
				return null;
			}
			return _tiles[p.x, p.y];
		}

		public void HideValidRange()
		{
			AttackTargetOff();
			_attackTarget.Clear();
		}

		public void ShowAttackTarget(List<UnitBase> targets)
		{
			for (int i = 0; i < targets.Count; i++)
			{
				for (int j = 0; j < targets[i].Deployment.BodySize; j++)
				{
					_attackTarget.Add(targets[i].Deployment.GetBodyLoc(j));
				}
			}
			AttackTargetOn();
		}

		public BattleUnit GetCloser(Point point)
		{
			float num = 9999f;
			Point p = null;
			for (int i = 0; i < _attackTarget.Count; i++)
			{
				float num2 = Point.Distance(point, _attackTarget[i]);
				if (num2 < num)
				{
					num = num2;
					p = _attackTarget[i];
				}
			}
			return GetTile(p).Data.Unit;
		}

		public bool IsValidSelection(Point selected)
		{
			for (int i = 0; i < _attackTarget.Count; i++)
			{
				if (Point.Same(_attackTarget[i], selected))
				{
					return true;
				}
			}
			return false;
		}

		private void AttackTargetOn()
		{
			for (int i = 0; i < _attackTarget.Count; i++)
			{
				GetTile(_attackTarget[i]).BeAttack();
			}
		}

		private void AttackTargetOff()
		{
			for (int i = 0; i < _attackTarget.Count; i++)
			{
				GetTile(_attackTarget[i]).BeNormal();
			}
		}
	}
}
