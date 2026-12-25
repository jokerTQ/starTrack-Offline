using System.Collections.Generic;
using Dungeon2;
using Game.Core.Common;
using UnityEngine;

namespace Game.Player.Dungeon
{
	public class BattleRequest
	{
		private DungeonEvent _roleEvent;

		private Dictionary<string, BattleMobData> _battleMobs;

		private Vector3 _actPos = Vector3.zero;

		public BattleRequest()
		{
			_roleEvent = new DungeonEvent();
		}

		public void AddBattleMob(string uid, Vector3 capForward, Vector3 mobForward, bool isPlayer)
		{
			if (_battleMobs == null)
			{
				_battleMobs = new Dictionary<string, BattleMobData>();
			}
			if (!_battleMobs.ContainsKey(uid))
			{
				int dgnCombatStatus = GetDgnCombatStatus(capForward, mobForward, isPlayer);
				DebugTool.Log("Add battle mob :{0}, {1}", uid, dgnCombatStatus);
				_battleMobs.Add(uid, new BattleMobData(isAct: false, dgnCombatStatus));
			}
		}

		public static int GetDgnCombatStatus(Vector3 capForward, Vector3 mobForward, bool isPlayer = true)
		{
			float num = Mathf.Abs(Vector3.Angle(capForward, mobForward));
			if (isPlayer)
			{
				if (num < 90f)
				{
					return 2;
				}
				return 4;
			}
			if (num < 20f)
			{
				return 1;
			}
			if (num < 90f)
			{
				return 3;
			}
			return 4;
		}

		public void CheckFireInteract()
		{
			if (_battleMobs == null)
			{
				return;
			}
			foreach (KeyValuePair<string, BattleMobData> battleMob in _battleMobs)
			{
				if (!battleMob.Value.IsAct)
				{
					return;
				}
			}
			if (_actPos == Vector3.zero)
			{
				DebugTool.LogWarn("System Doesn't set act pos, auto set now pos");
				SetActPos(SingletonBase<DungeonManager>.FInstanced.GetCaptainPos());
			}
			_roleEvent.Reset();
			_roleEvent.AddIntArg((int)_actPos.x);
			_roleEvent.AddIntArg((int)_actPos.z);
			_roleEvent.AddIntArg(1);
			using (Dictionary<string, BattleMobData>.Enumerator enumerator2 = _battleMobs.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					_roleEvent.AddStrArg(enumerator2.Current.Key + '_' + enumerator2.Current.Value.CombatStatus);
				}
			}
			DungeonManager.Dispatch(11, _roleEvent);
		}

		public void CheckMob(string uid)
		{
			if (_battleMobs != null && _battleMobs.ContainsKey(uid))
			{
				_battleMobs[uid].IsAct = true;
			}
		}

		public void Clear()
		{
			if (_roleEvent != null)
			{
				_roleEvent.Reset();
			}
			if (_battleMobs != null)
			{
				_battleMobs.Clear();
			}
			_actPos = Vector3.zero;
		}

		public void SetActPos(Vector3 pos)
		{
			_actPos = pos;
		}
	}
}
