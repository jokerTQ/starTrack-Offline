using System.Collections.Generic;
using Game.Battle.Map;
using Game.Battle.Role;
using Game.Battle.Role.Doll;
using Game.Core.Common.FSM;
using UnityEngine;

namespace Game.Battle.Perform.Command
{
	public class MovePerformCmd : PerformCmdBase
	{
		private BattleUnitManager UnitMng;

		private MapManager _mapManager;

		private AttackData Data;

		private BattleDoll Doll;

		private List<Vector3> Paths;

		public MovePerformCmd(StateUserData userData, AttackData data)
		{
			UnitMng = userData.Get<BattleUnitManager>("UnitManager");
			_mapManager = userData.Get<MapManager>("MapManager");
			Data = data;
			Doll = data.Attacker.Doll;
			Paths = data.Paths;
		}

		protected override void OnDataUpdate()
		{
			if (Data != null && Data.Paths.Count >= 1)
			{
				_mapManager.MoveUnit(Data.Attacker, Data.FinalPoint);
			}
		}

		protected override void OnExecute()
		{
			UnitMng.MoveDoll(Doll, Paths, base.PlayEnd);
		}

		protected override void ToResult()
		{
			UnitMng.MoveDollToResult(Doll, Paths);
			PlayEnd();
		}
	}
}
