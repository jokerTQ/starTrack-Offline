using System.Collections.Generic;
using Game.Battle.Role;
using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class UnitSelectHpBarHandler : HandlerBase
	{
		public UnitSelectHpBarHandler(StateUserData userData)
			: base(userData)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			List<BattleUnit> units = _unitManager.Units;
			for (int i = 0; i < _unitManager.UnitsCount; i++)
			{
				if (units[i].Property.Data.appear)
				{
					if (units[i].IsAreaSelect)
					{
						_panelBattle.BattleHpBarCtrl.ShowHpBar(units[i]);
					}
					else
					{
						_panelBattle.BattleHpBarCtrl.HideHpBar(units[i]);
					}
				}
			}
		}
	}
}
