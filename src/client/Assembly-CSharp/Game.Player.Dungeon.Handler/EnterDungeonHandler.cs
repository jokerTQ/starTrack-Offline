using System.Collections.Generic;
using Dungeon2;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Player.Battle;
using Game.Player.Dungeon.Converter;
using Game.Player.Role;
using UnityEngine;

namespace Game.Player.Dungeon.Handler
{
	public class EnterDungeonHandler : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			PlayerDungeon.RpcLog(cmd, intargs, strargs);
			if (!SingletonBase<PlayerDungeon>.Instance.IsInGame)
			{
				SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo = BuildStageFloorInfo(strargs[0]);
				SingletonBase<PlayerDungeon>.Instance.CurInstance = intargs[0];
				SingletonBase<PlayerDungeon>.Instance.IsReconnect = intargs[1] == 1;
				if (SingletonBase<PlayerDungeon>.Instance.IsReconnect)
				{
					BuildReconnectInfo(strargs);
				}
				else
				{
					CreateRoleData(strargs);
				}
				SingletonBase<PlayerDungeon>.Instance.IsInGame = true;
				SingletonBase<PlayerDungeon>.Instance.SalvageHolder.Clear();
				SingletonBase<PlayerDungeon>.Instance.IsMobMove = false;
				PlayerDungeon.Dispatch(2);
			}
		}

		private SectionFloorInfo BuildStageFloorInfo(string jsonStr)
		{
			SectionFloorInfo obj = null;
			if (!JsonSerializationUtil.DeserializeObject(jsonStr, ref obj, new SectionFloorInfoConverter()))
			{
				obj = SectionFloorInfo.Empty;
			}
			return obj;
		}

		private void CreateRoleData(List<string> strargs)
		{
			List<RoleData>[] obj = null;
			JsonSerializationUtil.DeserializeObject(strargs[1], ref obj);
			SingletonBase<PlayerBattle>.Instance.TeamRoles = obj;
		}

		private void BuildReconnectInfo(List<string> strargs)
		{
			ReconnectInfo reconnectInfo = new ReconnectInfo();
			List<List<int>> obj = new List<List<int>>();
			List<InteractArgument> list = new List<InteractArgument>();
			if (JsonSerializationUtil.DeserializeObject(strargs[1], ref obj))
			{
				for (int i = 0; i < obj.Count; i++)
				{
					List<int> list2 = obj[i];
					int uid = list2[0];
					int unitType = list2[1];
					bool isLock = list2[2] == 1;
					bool status = list2[3] == 1;
					InteractArgument item = new InteractArgument(uid, unitType, isLock, status);
					list.Add(item);
				}
			}
			List<RoleData>[] obj2 = null;
			JsonSerializationUtil.DeserializeObject(strargs[2], ref obj2);
			SingletonBase<PlayerBattle>.Instance.TeamRoles = obj2;
			reconnectInfo.Interacts = list;
			float x = float.Parse(strargs[3]);
			float z = float.Parse(strargs[4]);
			reconnectInfo.LastPosition = new Vector3(x, 0f, z) + DungeonDefine.MAP_OFFSET;
			int transportTargetUid = int.Parse(strargs[5]);
			reconnectInfo.TransportTargetUid = transportTargetUid;
			string text = strargs[6];
			if (text != string.Empty)
			{
				List<string> obj3 = null;
				JsonSerializationUtil.DeserializeObject(text, ref obj3);
				if (obj3 != null)
				{
					reconnectInfo.BattleMob.AddRange(obj3);
				}
			}
			SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo.ReconnectInfo = reconnectInfo;
		}
	}
}
