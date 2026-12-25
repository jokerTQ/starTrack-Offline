using System;
using System.Collections;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Player.Dungeon;
using Game.Utility;
using TitanUtil;
using UnityEngine;

namespace Dungeon2
{
	public class RoleCtrler
	{
		public Vector3 playerMoveTargetPos;

		public int playerRoleCount;

		public int enemyCount;

		public int killedEnemyCount;

		public int enemyCountWithoutHide;

		private IDollContainer _captain;

		private IDollContainer[] _teamMembers;

		private IDollContainer[] _enemys;

		private DungeonEvent _roleEvent;

		private Dictionary<string, string> _enemyLastPos;

		public RoleCtrler()
		{
			_roleEvent = new DungeonEvent();
		}

		public void OnUpdate()
		{
			for (int i = 0; i < playerRoleCount; i++)
			{
				_teamMembers[i].OnUpdate();
			}
			for (int j = 0; j < enemyCount; j++)
			{
				_enemys[j].OnUpdate();
			}
			SavePrefEnemyPos();
		}

		public void InitTeam(int count)
		{
			playerRoleCount = count;
			_teamMembers = new IDollContainer[count];
			MemberContainer memberContainer = new MemberContainer(0, new PathMoveHandler());
			memberContainer.Init();
			memberContainer.InitSound();
			_teamMembers[0] = memberContainer;
			_captain = memberContainer;
			if (count > 1)
			{
				MemberContainer memberContainer2 = memberContainer;
				for (int i = 1; i < count; i++)
				{
					MemberContainer memberContainer3 = new MemberContainer(i, new FollowerPathMoveHandler());
					memberContainer3.SetFrontMember(memberContainer2);
					memberContainer3.SetCaptain(memberContainer);
					memberContainer2.SetBackMember(memberContainer3);
					memberContainer3.Init();
					memberContainer2 = memberContainer3;
					_teamMembers[i] = memberContainer3;
				}
			}
		}

		public void InitEnemy(int count)
		{
			enemyCount = count;
			enemyCountWithoutHide = 0;
			_enemys = new IDollContainer[count];
			for (int i = 0; i < count; i++)
			{
				_enemys[i] = new EnemyContainer(i, new EnemyMoveHandler());
				_enemys[i].Init();
			}
		}

		public void SetMemberDoll(int order, IDungeonDoll member)
		{
			SetDoll(0, order, member);
		}

		public IDungeonDoll GetMemberDoll(int order)
		{
			return GetDoll(0, order);
		}

		public void SetEnemyDoll(int order, int sid, DungeonDoll enemy)
		{
			IDollContainer[] enemys = _enemys;
			if (enemys == null || order >= enemys.Length || order < 0)
			{
				DebugTool.LogError("Player's role order is out of range, team:{0} order:{1}", 1, order);
				return;
			}
			EnemyContainer enemyContainer = (EnemyContainer)enemys[order];
			enemyContainer.SetDoll(enemy);
			R_DesignDgnMobAIRow row = RTDesignUtil.DgnMobAIForm.GetRow(RTDesignUtil.MobGroupForm.GetRow(sid).ActionId);
			enemyContainer.AIType = (MobAIType)row.GuideLine;
			if (row.SleepChance > UnityEngine.Random.Range(0, 100))
			{
				enemyContainer.NowStatus = MobActStatus.Asleep;
			}
		}

		public int GetDollOrder(int teamType, string uid)
		{
			IDollContainer[] team = GetTeam(teamType);
			int num = team.Length;
			for (int i = 0; i < num; i++)
			{
				IDollContainer dollContainer = team[i];
				IDungeonDoll doll = dollContainer.GetDoll();
				if (doll != null && doll.GetUId() == uid)
				{
					return i;
				}
			}
			return -1;
		}

		public IDungeonDoll GetEnemyDoll(Vector3 clickPos)
		{
			for (int i = 0; i < enemyCount; i++)
			{
				IDollContainer dollContainer = _enemys[i];
				IDungeonDoll doll = dollContainer.GetDoll();
				if (doll != null && Vector3.Distance(clickPos, doll.GetPosition()) < 1f)
				{
					return doll;
				}
			}
			return null;
		}

		public IDungeonDoll GetEnemyDoll(string uid)
		{
			for (int i = 0; i < enemyCount; i++)
			{
				IDollContainer dollContainer = _enemys[i];
				IDungeonDoll doll = dollContainer.GetDoll();
				if (doll != null && doll.GetUId() == uid)
				{
					return doll;
				}
			}
			return null;
		}

		public bool CheckInteractValid(IInteractively src, IDungeonUnit target)
		{
			if (target == null)
			{
				return false;
			}
			Vector3 position = target.GetPosition();
			int size = target.GetSize();
			InteractRangeSetting interactRangeSetting = src.GetInteractRangeSetting(target.GetInteractedType());
			return CheckInteractValid(src.GetPosition(), src.GetForward(), position, size, interactRangeSetting);
		}

		public static bool CheckInteractValid(Vector3 srcPos, Vector3 srcForward, Vector3 targetPos, int bodySize, InteractRangeSetting rangeSetting)
		{
			if (rangeSetting.angle == 0f || rangeSetting.radius == 0f)
			{
				return false;
			}
			if (bodySize == 1)
			{
				return DungeonUtil.InInteractRange(srcPos, srcForward, targetPos, rangeSetting.radius, rangeSetting.angle);
			}
			int num = DungeonDefine.VEC_3_3_MAP.Length;
			for (int i = 0; i < num; i++)
			{
				if (DungeonUtil.InInteractRange(srcPos, srcForward, targetPos + DungeonDefine.VEC_3_3_MAP[i], rangeSetting.radius, rangeSetting.angle))
				{
					return true;
				}
			}
			return false;
		}

		private void SetDoll(int teamType, int order, IDungeonDoll doll)
		{
			IDollContainer[] team = GetTeam(teamType);
			if (team == null || order >= team.Length || order < 0)
			{
				DebugTool.LogError("Player's role order is out of range, team:{0} order:{1}", teamType, order);
			}
			else
			{
				team[order].SetDoll(doll);
			}
		}

		public IDungeonDoll GetDollByUId(int teamType, string uid)
		{
			int dollOrder = GetDollOrder(teamType, uid);
			if (dollOrder != -1)
			{
				return GetDoll(teamType, dollOrder);
			}
			return null;
		}

		public IDungeonDoll GetDoll(int teamType, int order)
		{
			IDollContainer[] team = GetTeam(teamType);
			if (team == null || order >= team.Length || order < 0)
			{
				DebugTool.LogError("Player's role order is out of range, team:{0} order:{1}", teamType, order);
				return null;
			}
			return team[order].GetDoll();
		}

		public int GetTeamCount(int teamType)
		{
			IDollContainer[] team = GetTeam(teamType);
			if (team == null)
			{
				return 0;
			}
			return team.Length;
		}

		public IDollContainer[] GetTeam(int teamType)
		{
			switch (teamType)
			{
			case 0:
				return _teamMembers;
			case 1:
				return _enemys;
			default:
				return null;
			}
		}

		public bool IsCaptainMoving()
		{
			return _teamMembers[0].GetDoll().IsMoving();
		}

		public void MoveMember(List<Vector3> positionNodes)
		{
			if (positionNodes != null && positionNodes.Count > 0)
			{
				DebugTool.Log(10, "##Move player paths:{0}", IListExtension.ToString(positionNodes));
				for (int i = 0; i < playerRoleCount; i++)
				{
					_teamMembers[i].StartMove(positionNodes);
				}
			}
		}

		public void StopMoveMember()
		{
			DebugTool.Log(10, "##Stop Move player");
			for (int i = 0; i < playerRoleCount; i++)
			{
				_teamMembers[i].StopMove();
			}
		}

		public void Attack(int attackTeam, int attackOrder = 0)
		{
			IDollContainer container = GetContainer(attackTeam, attackOrder);
			container.Attack();
		}

		public void EnemyInjured(List<int> attackeeOrders)
		{
			int num = 1;
			if (attackeeOrders != null && attackeeOrders.Count > 0)
			{
				DebugTool.Log(10, "injure team:{0} orders:{1}", num, IListExtension.ToString(attackeeOrders));
				Vector3 captainPos = GetCaptainPos();
				Vector3 forward = ((IDungeonUnit)GetCaptain()).GetForward();
				BattleRequest battleReq = SingletonBase<PlayerDungeon>.FInstanced.BattleReq;
				battleReq.Clear();
				battleReq.SetActPos(captainPos);
				SingletonBase<DungeonManager>.Instance.LockAndReleaseInput("PlayerInteractLock");
				for (int i = 0; i < attackeeOrders.Count; i++)
				{
					int order = attackeeOrders[i];
					IDollContainer container = GetContainer(num, order);
					battleReq.AddBattleMob(container.GetDoll().GetUId(), forward, ((IDungeonUnit)container.GetDoll()).GetForward(), isPlayer: true);
					container.Hurt();
				}
			}
		}

		public void Interact(int interactTeam, int interactOrder = 0)
		{
			IDollContainer container = GetContainer(interactTeam, interactOrder);
			container.Interact();
		}

		public Vector3 GetMemberPos(int order)
		{
			if (_teamMembers == null || playerRoleCount == 0 || order < 0 || order >= playerRoleCount || _teamMembers[order].GetDoll() == null)
			{
				return Vector3.zero;
			}
			return _teamMembers[order].GetDoll().GetPosition();
		}

		public void RemoveRole(int teamType, string uid)
		{
			int dollOrder = GetDollOrder(teamType, uid);
			RemoveRole(teamType, dollOrder);
		}

		public void RemoveRole(int teamType, int order)
		{
			IDollContainer container = GetContainer(teamType, order);
			if (container == null || container.GetDoll() == null)
			{
				DebugTool.LogWarn("Unknow Role order to remove team:{0}   order:{0}", teamType, order);
			}
			else
			{
				IGameObject doll = container.GetDoll();
				GlobalFunc.DestroyAndGC(doll.GetObject());
				container.SetDoll(null);
			}
		}

		public Vector3 GetCaptainPos()
		{
			return GetMemberPos(0);
		}

		public IDungeonDoll GetCaptain()
		{
			object result;
			if (_captain != null)
			{
				IDungeonDoll doll = _captain.GetDoll();
				result = doll;
			}
			else
			{
				result = null;
			}
			return (IDungeonDoll)result;
		}

		public void Release()
		{
			_captain = null;
			if (_teamMembers != null)
			{
				for (int i = 0; i < playerRoleCount; i++)
				{
					_teamMembers[i].Release();
				}
				_teamMembers = null;
			}
			if (_enemys != null)
			{
				for (int j = 0; j < enemyCount; j++)
				{
					_enemys[j].Release();
				}
				_enemys = null;
			}
			killedEnemyCount = 0;
		}

		private IDollContainer GetContainer(int teamType, int order)
		{
			IDollContainer[] team = GetTeam(teamType);
			if (team == null || order < 0 || order >= team.Length)
			{
				DebugTool.LogError("order is out of range: team {0} -> {1}", teamType, order);
				return null;
			}
			return team[order];
		}

		private void InitEnemyLastPosDict()
		{
			if (_enemyLastPos == null)
			{
				_enemyLastPos = new Dictionary<string, string>();
			}
			else
			{
				_enemyLastPos.Clear();
			}
		}

		public void RecordEnemyPos(string uid, Vector3 bornPos, Vector3 pos)
		{
			if (_enemyLastPos != null)
			{
				_enemyLastPos[uid] = pos.ToString("F3");
			}
		}

		public void ClearEnemyPosRecord()
		{
			InitEnemyLastPosDict();
			PlayerPrefs.DeleteKey("EnemysLastPos");
			Debug.Log("ClearEnemyPosRecord");
		}

		private void SavePrefEnemyPos()
		{
			if (_enemyLastPos != null)
			{
				string text = _enemyLastPos.toJson();
				if (text != null)
				{
					PlayerPrefs.SetString("EnemysLastPos", text);
				}
			}
		}

		public void ReadLastEnemyPos()
		{
			InitEnemyLastPosDict();
			string @string = PlayerPrefs.GetString("EnemysLastPos", string.Empty);
			if (@string != string.Empty)
			{
				Hashtable hashtable = @string.hashtableFromJson();
				foreach (DictionaryEntry item in hashtable)
				{
					_enemyLastPos[item.Key.ToString()] = item.Value.ToString();
				}
			}
			Debug.Log("ReadLastEnemyPos");
		}

		public Vector3 GetEnemyLastPos(string uid, Vector3 defaultValue)
		{
			Vector3 result = defaultValue;
			if (_enemyLastPos != null && _enemyLastPos.ContainsKey(uid))
			{
				string text = _enemyLastPos[uid];
				text = text.Replace("(", string.Empty);
				text = text.Replace(")", string.Empty);
				string[] array = text.Split(',');
				try
				{
					result = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
				}
				catch (Exception ex)
				{
					Log.Error("{0} Exception caught.", ex.Message);
				}
			}
			return result;
		}

		public int ReCountKilledEnemyCount()
		{
			killedEnemyCount = GetTotalEnemyCountWithoutHideCase();
			if (_enemys != null)
			{
				for (int i = 0; i < enemyCount; i++)
				{
					IDungeonDoll doll = _enemys[i].GetDoll();
					if (doll != null && doll.IsActive() && !doll.GetUId().StartsWith("4"))
					{
						killedEnemyCount--;
					}
				}
			}
			return killedEnemyCount;
		}

		public int GetTotalEnemyCountWithoutHideCase()
		{
			if (enemyCountWithoutHide <= 0 && _enemys != null)
			{
				for (int i = 0; i < enemyCount; i++)
				{
					IDungeonDoll doll = _enemys[i].GetDoll();
					if (doll != null && !doll.GetUId().StartsWith("4"))
					{
						enemyCountWithoutHide++;
					}
				}
			}
			return enemyCountWithoutHide;
		}
	}
}
