using Game.Common;

namespace Game.Battle.Role
{
	public class ObstacleProperty : BattleRoleProperty
	{
		public ObstacleProperty()
		{
			base.UITeam = EnTeam.Obstacle;
			base.GameTeam = EnTeam.Obstacle;
			base.Size = EnDeploymentSize.One;
		}
	}
}
