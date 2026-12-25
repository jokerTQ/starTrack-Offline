using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Player.Battle;
using Game.Player.Role;

namespace Game.Player.Dungeon.Handler
{
	public class SkillHandler : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			List<RoleUpdate> obj = null;
			JsonSerializationUtil.DeserializeObject(strargs[0], ref obj);
			SingletonBase<PlayerRole>.Instance.UpdateTeamRoles(SingletonBase<PlayerBattle>.Instance.TeamRoles, obj);
			PlayerDungeon.Dispatch(9);
			PlayerDungeon.Dispatch(22);
		}
	}
}
