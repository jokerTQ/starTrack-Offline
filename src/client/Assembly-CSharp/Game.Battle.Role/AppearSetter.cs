using Game.Battle.Map;
using Game.Battle.TimeLine;
using Game.Common;
using UnityEngine;

namespace Game.Battle.Role
{
	public class AppearSetter
	{
		private MapManager _mapManager;

		private TimeLineManager _timeLineMng;

		private TeamCtrl _teamCtrl;

		public AppearSetter(MapManager mapManager, TimeLineManager timeLine, TeamCtrl teamCtrl)
		{
			_mapManager = mapManager;
			_timeLineMng = timeLine;
			_teamCtrl = teamCtrl;
		}

		public void Appear(BattleUnit appearUnit, DeploymentInfo deploymentInfo)
		{
			appearUnit.Deployment.Center = deploymentInfo.Center;
			if (appearUnit.Property.Hp <= 0f)
			{
				_teamCtrl.AddMember(EnTeam.Death, appearUnit);
				appearUnit.IsDeath = true;
			}
			else
			{
				_teamCtrl.AddMember(appearUnit);
				_timeLineMng.AddUnit(appearUnit);
			}
			_mapManager.SetUnitToMap(appearUnit);
			appearUnit.Doll.transform.position = _mapManager.GetTilePosition(appearUnit.Deployment.Center);
			appearUnit.Doll.transform.rotation = Quaternion.Euler(deploymentInfo.Direction);
		}

		public void ChangeRole(BattleUnit currentUnit, BattleUnit targetUnit)
		{
			_teamCtrl.RemoveMember(currentUnit);
			_mapManager.PickUnitFromMap(currentUnit);
			targetUnit.Deployment.Center = currentUnit.Deployment.Center;
			targetUnit.Doll.transform.position = currentUnit.Doll.transform.position;
			targetUnit.Doll.transform.rotation = currentUnit.Doll.transform.rotation;
			_teamCtrl.AddMember(targetUnit);
			_timeLineMng.ChangeRole(currentUnit, targetUnit);
			_mapManager.SetUnitToMap(targetUnit);
		}
	}
}
