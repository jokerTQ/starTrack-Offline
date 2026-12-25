using System;
using System.Collections.Generic;
using Game.Battle.Cameras;
using Game.Battle.Res;
using Game.Battle.Role.Doll;
using Game.Battle.Skill;
using Game.Battle.Skill.Cinematic;
using Game.Common;
using Game.Common.Role.Doll;
using Game.Core.Common.FSM;
using Game.Core.Extension;
using Game.Core.Util;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Role
{
	public class BattleUnitManager : MonoBehaviour
	{
		private class BscCinemaKindComparer : IEqualityComparer<BscCinemaKind>
		{
			private static BscCinemaKindComparer _inst;

			internal static BscCinemaKindComparer CommInst
			{
				get
				{
					if (_inst == null)
					{
						_inst = new BscCinemaKindComparer();
					}
					return _inst;
				}
			}

			public bool Equals(BscCinemaKind x, BscCinemaKind y)
			{
				return x == y;
			}

			public int GetHashCode(BscCinemaKind x)
			{
				return (int)x;
			}
		}

		private const string c_gameobj_name = "UnitManager";

		private List<BattleUnit> _units;

		private BattleResManager ResManager;

		private CoroutineHandle playAttackCorHandle;

		private AttackArgs _arg;

		private Action _mActAttDo;

		private CoroutineHandle _runAwayCorHandler;

		private RunawayArgs _mcRunArgs;

		private CoroutineHandle _playDeathCorHandler;

		private DeathArgs _mcDeathArgs;

		private List<BattleUnit> _mtUnits;

		private CoroutineHandle _changeCorHandler;

		private ChangeArgs _mcChgArgs;

		public List<BattleUnit> Units => new List<BattleUnit>(_units);

		public int UnitsCount => _units.Count;

		public List<BattleUnit> Deaths { get; set; }

		public List<BattleUnit> VictoryMember { get; set; }

		private BattleDollMoveBehaviour MoveCtrller { get; set; }

		private Dictionary<BscCinemaKind, AttackBehavior> AttackCtrlNary { get; set; }

		private SpellBehavior SpellCtrl { get; set; }

		public FxSpellCtrl FxSpell => SpellCtrl.FxSpell;

		private RunawayBehaviour RunAwayCtrl { get; set; }

		private DeathBehaviour DeathCtrl { get; set; }

		private ChangeBehaviour ChangeCtrl { get; set; }

		public static BattleUnitManager Create(Transform parent)
		{
			if (!parent)
			{
				return null;
			}
			BattleUnitManager battleUnitManager = null;
			Transform transform = parent.FindChild("UnitManager");
			if (!transform)
			{
				battleUnitManager = GameObjectUtil.CreateAndAddComponent<BattleUnitManager>();
				parent.AddChild(battleUnitManager.transform, resetLocal: true);
			}
			battleUnitManager._units = new List<BattleUnit>();
			battleUnitManager.Deaths = new List<BattleUnit>();
			return battleUnitManager;
		}

		private void OnDestroy()
		{
			if (Deaths != null && Deaths.Count > 0)
			{
				Deaths.Clear();
			}
			if (AttackCtrlNary != null && AttackCtrlNary.Count > 0)
			{
				AttackCtrlNary.Clear();
			}
			if (_units != null && _units.Count > 0)
			{
				for (int i = 0; i < _units.Count; i++)
				{
					if (_units[i] != null)
					{
						_units[i].Dispose();
					}
				}
				_units.Clear();
			}
			ResManager = null;
		}

		public void InitBehaviour(StateUserData data)
		{
			ResManager = data.Get<BattleResManager>("ResManager");
			InitMovement(data);
			InitAttackCtrl(data);
			InitSpellCtrl(data);
			InitRunAwayCtrl(data);
			InitDeathCtrl(data);
			InitChangeCtrl(data);
		}

		public void AddUnit(BattleUnit unit)
		{
			if (!_units.Contains(unit))
			{
				_units.Add(unit);
				unit.Doll.transform.parent = base.gameObject.transform;
			}
		}

		public void RemoveUnit(BattleUnit unit)
		{
			if (_units.Contains(unit))
			{
				_units.Remove(unit);
			}
		}

		public void DestroyUnit(BattleUnit unit)
		{
			if (_units.Contains(unit))
			{
				_units.Remove(unit);
				UnityEngine.Object.Destroy(unit.Doll.gameObject);
				unit.Dispose();
			}
		}

		public BattleUnit GetUnit(int index)
		{
			return _units[index];
		}

		public List<BattleUnit> GetAppearPlayers()
		{
			return GetAppearTeamMembers(EnTeam.Player);
		}

		public List<BattleUnit> GetAppearEnemys()
		{
			return GetAppearTeamMembers(EnTeam.Enemy);
		}

		private List<BattleUnit> GetAppearTeamMembers(EnTeam team)
		{
			List<BattleUnit> list = new List<BattleUnit>();
			for (int i = 0; i < _units.Count; i++)
			{
				if (_units[i].Property.IsAppear && _units[i].GameTeam == team)
				{
					list.Add(_units[i]);
				}
			}
			return list;
		}

		public void MoveDoll(BattleDoll currentDoll, List<Vector3> paths, Action callback)
		{
			DollMoveArgs dollMoveArgs = new DollMoveArgs();
			dollMoveArgs.doll = currentDoll;
			dollMoveArgs.paths = paths;
			dollMoveArgs.OnMoveFinish = callback;
			MoveCtrller.Execute(dollMoveArgs);
		}

		public void MoveDollToResult(BattleDoll currentDoll, List<Vector3> paths)
		{
			DollMoveArgs dollMoveArgs = new DollMoveArgs();
			dollMoveArgs.doll = currentDoll;
			dollMoveArgs.paths = paths;
			MoveCtrller.ForcedExcute(dollMoveArgs);
			MoveCtrller.MoveDollToResult();
		}

		protected T WillGetComponent<T>() where T : MonoBehaviour
		{
			T val = base.gameObject.GetComponent<T>();
			if (val == null)
			{
				val = base.gameObject.AddComponent<T>();
			}
			return val;
		}

		private void InitMovement(StateUserData data)
		{
			MoveCtrller = WillGetComponent<BattleDollMoveBehaviour>();
			MoveCtrller.BatCamera = data.Get<BatCameraCtrl>("CameraCtrl");
		}

		private IEnumerator<float> AfterDirectorLoad(BscDirector cDirector, Action _cb)
		{
			if (!cDirector)
			{
				_cb?.SafeInvoke();
				yield break;
			}
			while (!cDirector.Loaded)
			{
				yield return Timing.WaitForOneFrame;
			}
			while (!cDirector.IsInitialized)
			{
				yield return Timing.WaitForOneFrame;
			}
			while (cDirector.IsLoading)
			{
				yield return Timing.WaitForOneFrame;
			}
			_cb.SafeInvoke();
		}

		private IEnumerator<float> AfterDirectorLoad(List<BscDirector> lstDirector, Action _cb)
		{
			if (lstDirector == null || lstDirector.Count <= 0)
			{
				yield break;
			}
			while (lstDirector.Count > 0)
			{
				for (int i = lstDirector.Count - 1; i >= 0; i--)
				{
					if (lstDirector[i].Loaded && lstDirector[i].IsInitialized && !lstDirector[i].IsLoading)
					{
						lstDirector.RemoveAt(i);
					}
				}
				if (lstDirector.Count > 0)
				{
					yield return Timing.WaitForOneFrame;
				}
			}
			_cb.SafeInvoke();
		}

		public void PlayAttack(AttackData data, Action callback, bool isNeedQuick)
		{
			_arg = new AttackArgs();
			_arg.AddData(data);
			if (ClientPrefs.SAVE_ENERGY_SETTING.SaveEnergy || isNeedQuick)
			{
				_arg.Director = ResManager.GetSkillDirector("battle_at");
			}
			else
			{
				_arg.Director = ResManager.GetSkillDirector(data.Skill.ScriptName);
			}
			if (_arg.Director == null)
			{
				Log.Error("Skill:( {0} ) dosen't preload !", data.Skill.ScriptName);
			}
			_mActAttDo = callback;
			playAttackCorHandle = Timing.RunCoroutine(AfterDirectorLoad(_arg.Director, AfterAttackDirLoadDo));
		}

		public void ForcedEndAttack(AttackData data)
		{
			_arg = new AttackArgs();
			_arg.AddData(data);
			if (Timing.IsRunning(playAttackCorHandle))
			{
				Timing.KillCoroutines(playAttackCorHandle);
			}
			if ((bool)_arg.Director && AttackCtrlNary[_arg.Director.CinemaKind] != null)
			{
				AttackCtrlNary[_arg.Director.CinemaKind].ForcedExcute(_arg);
				AttackCtrlNary[_arg.Director.CinemaKind].ForcedEndAttack();
			}
		}

		private void InitAttackCtrl(StateUserData data)
		{
			AttackCtrlNary = new Dictionary<BscCinemaKind, AttackBehavior>(BscCinemaKindComparer.CommInst);
			AttackBehavior attackBehavior = WillGetComponent<BoardAttackBehaviour>();
			attackBehavior.SetUserData(data);
			AttackCtrlNary.Add(BscCinemaKind.BoardSkill, attackBehavior);
			AttackBehavior attackBehavior2 = WillGetComponent<SpaceAttackBehaviour>();
			attackBehavior2.SetUserData(data);
			AttackCtrlNary.Add(BscCinemaKind.SpaceSkill, attackBehavior2);
		}

		private void AfterAttackDirLoadDo()
		{
			_arg.OnPlayEnd = _mActAttDo;
			AttackCtrlNary[_arg.Director.CinemaKind].Execute(_arg);
			_arg = null;
			_mActAttDo = null;
		}

		public void PlaySpell(AttackData data, Action callback)
		{
			SpellArgs spellArgs = new SpellArgs();
			spellArgs.Data = data;
			spellArgs.OnPlayEnd = callback;
			SpellCtrl.Execute(spellArgs);
		}

		public void ForcedEnd()
		{
			SpellCtrl.ForcedEndSpell();
		}

		private void InitSpellCtrl(StateUserData data)
		{
			SpellCtrl = WillGetComponent<SpellBehavior>();
			SpellCtrl.FxSpell = ResManager.FxSpell;
		}

		public void PlayRunAway(AttackData data, Action callback)
		{
			_mcRunArgs = new RunawayArgs();
			_mcRunArgs.Unit = data.Attacker;
			_mcRunArgs.Director = ResManager.GetSkillDirector(data.Skill.ScriptName);
			if (_mcRunArgs.Director == null)
			{
				Log.Error("Skill:( {0} ) dosen't preload !", data.Skill.ScriptName);
			}
			_mcRunArgs.OnPlayEnd = callback;
			_runAwayCorHandler = Timing.RunCoroutine(AfterDirectorLoad(_mcRunArgs.Director, AfterRunAwayLoadDo));
		}

		public void ForcedEndRunAway()
		{
			if (Timing.IsRunning(_runAwayCorHandler))
			{
				Timing.KillCoroutines(_runAwayCorHandler);
			}
		}

		private void AfterRunAwayLoadDo()
		{
			RunAwayCtrl.Execute(_mcRunArgs);
			_mcRunArgs = null;
		}

		private void InitRunAwayCtrl(StateUserData data)
		{
			RunAwayCtrl = WillGetComponent<RunawayBehaviour>();
			RunAwayCtrl.BatCamera = data.Get<BatCameraCtrl>("CameraCtrl");
		}

		public void PlayDeath(List<BattleUnit> units, bool isLast, Action callback)
		{
			_mcDeathArgs = new DeathArgs();
			List<BscDirector> list = new List<BscDirector>();
			for (int i = 0; i < units.Count; i++)
			{
				BscDirector skillDirector = ResManager.GetSkillDirector(units[i].Property.DeathScript);
				if (skillDirector != null)
				{
					list.Add(skillDirector);
				}
			}
			_mtUnits = units;
			_mcDeathArgs.IsLast = isLast;
			_mcDeathArgs.OnPlayEnd = callback;
			_playDeathCorHandler = Timing.RunCoroutine(AfterDirectorLoad(list, OnAfterLoadDeathDo));
		}

		public void ForcedEndPlayDeath(List<BattleUnit> units)
		{
			if (Timing.IsRunning(_playDeathCorHandler))
			{
				Timing.KillCoroutines(_playDeathCorHandler);
			}
			DeathArgs deathArgs = new DeathArgs();
			for (int i = 0; i < units.Count; i++)
			{
				deathArgs.AddDeathUnit(units[i]);
			}
			DeathCtrl.ForcedExcute(deathArgs);
			DeathCtrl.ForcedEndDeath();
		}

		private void OnAfterLoadDeathDo()
		{
			for (int i = 0; i < _mtUnits.Count; i++)
			{
				_mcDeathArgs.AddDeathUnit(_mtUnits[i], ResManager.GetSkillDirector(_mtUnits[i].Property.DeathScript, bInit: false));
			}
			DeathCtrl.Execute(_mcDeathArgs);
			_mtUnits = null;
			_mcDeathArgs = null;
		}

		private void InitDeathCtrl(StateUserData data)
		{
			DeathCtrl = WillGetComponent<DeathBehaviour>();
			DeathCtrl.UnitManager = this;
			DeathCtrl.BatCamera = data.Get<BatCameraCtrl>("CameraCtrl");
		}

		private void OnChgLoadDo()
		{
			ChangeCtrl.Execute(_mcChgArgs);
		}

		public void PlayChange(ChangeData data, Action callback)
		{
			_mcChgArgs = new ChangeArgs();
			_mcChgArgs.Data = data;
			_mcChgArgs.Director = ResManager.GetSkillDirector(data.Skill.ScriptName);
			if (_mcChgArgs.Director == null)
			{
				Log.Error("Skill:( {0} ) dosen't preload !", data.Skill.ScriptName);
			}
			_mcChgArgs.OnPlayEnd = callback;
			_changeCorHandler = Timing.RunCoroutine(AfterDirectorLoad(_mcChgArgs.Director, OnChgLoadDo));
		}

		public void ForcedEndChange()
		{
			if (Timing.IsRunning(_playDeathCorHandler))
			{
				Timing.KillCoroutines(_playDeathCorHandler);
			}
		}

		private void InitChangeCtrl(StateUserData data)
		{
			ChangeCtrl = WillGetComponent<ChangeBehaviour>();
			ChangeCtrl.BatCamera = data.Get<BatCameraCtrl>("CameraCtrl");
		}
	}
}
