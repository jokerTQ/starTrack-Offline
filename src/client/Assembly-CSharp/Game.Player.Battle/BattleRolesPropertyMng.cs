using System.Collections.Generic;
using Game.Battle.Role;
using Game.Player.Role;
using TitanUtil;

namespace Game.Player.Battle
{
	public class BattleRolesPropertyMng
	{
		private Dictionary<int, BattleRoleProperty> _battleRolePropertyDic;

		public BattleRolesPropertyMng()
		{
			_battleRolePropertyDic = new Dictionary<int, BattleRoleProperty>();
		}

		public void CreateBatRoleProperty(RoleData role, int order)
		{
			if (!_battleRolePropertyDic.ContainsKey(order))
			{
				_battleRolePropertyDic.Add(order, new BattleRoleProperty(role, order));
			}
		}

		public void Clear()
		{
			if (_battleRolePropertyDic == null || _battleRolePropertyDic.Count <= 0)
			{
				return;
			}
			foreach (BattleRoleProperty value in _battleRolePropertyDic.Values)
			{
				value.Dispose();
			}
			_battleRolePropertyDic.Clear();
		}

		public BattleRoleProperty GetRoleProperty(int roleID)
		{
			BattleRoleProperty value = null;
			if (!_battleRolePropertyDic.TryGetValue(roleID, out value))
			{
				Log.Error("GetRoleProperty: " + roleID);
				return null;
			}
			return value;
		}

		public void Change(int current, int target)
		{
			BattleRoleProperty battleRoleProperty = _battleRolePropertyDic[current];
			BattleRoleProperty battleRoleProperty2 = _battleRolePropertyDic[target];
			_battleRolePropertyDic[target] = battleRoleProperty;
			_battleRolePropertyDic[current] = battleRoleProperty2;
			battleRoleProperty.ChangeOrder(target);
			battleRoleProperty2.ChangeOrder(current);
		}
	}
}
