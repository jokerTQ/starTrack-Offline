using System;
using System.Collections.Generic;
using Game.Battle.Board;
using Game.Battle.Cameras;
using Game.Battle.FSM;
using Game.Battle.Map;
using Game.Battle.Mouse;
using Game.Battle.Mouse.Cursor;
using Game.Battle.Perform;
using Game.Battle.Res;
using Game.Battle.Role;
using Game.Battle.Role.Doll;
using Game.Battle.Skill;
using Game.Battle.TargetHandler;
using Game.Battle.TimeLine;
using Game.Common;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Core.Scene.Module;
using Game.Core.Util;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Battle;
using Game.Res.Audio;
using Game.Res.Scene;
using Game.Scene;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Common
{
	public class BattleDataInitializer : CBaseSmallObj
	{
		private SceneProgressRecorder ProgressRecoder;

		private GameObject _hndObject;

		private Action OnDeinitialize;

		private bool isLog = true;

		private GameObject _board;

		private BattleResManager ResManager;

		private MapManager _mapManager;

		private TimeLineManager _timeLineMng;

		private TeamCtrl _teamCtrl;

		private BattleUnitManager _unitManager;

		private AppearSetter _appearSetter;

		private BatCameraCtrl _cameraCtrl;

		private MouseInputer _mouseInput;

		private BatCursorCtrl _cursorCtrl;

		private PanelBattle _panelBattle;

		private SkillAreaCtrl _areaCtrl;

		private AttackRangeCtrl _rngCtrl;

		private Color _cameraColor;

		private Transform transform => _hndObject.transform;

		public StateUserData BattleData { get; private set; }

		private PerformManager PerformMng { get; set; }

		protected override void OnDestroy()
		{
			if (ResManager != null)
			{
				ResManager.RemoveBattlePanel();
				ResManager = null;
			}
			if (BattleData != null)
			{
				BattleData.Dispose();
			}
			BattleData = null;
			BR.KillObject(_hndObject);
			_hndObject = null;
			BR.KillObject(_board);
			_board = null;
			ProgressRecoder = null;
			OnDeinitialize = null;
			BR.KillObject(_mapManager);
			_mapManager = null;
			_timeLineMng = null;
			_teamCtrl = null;
			_unitManager = null;
			_appearSetter = null;
			_cameraCtrl = null;
			_rngCtrl = null;
			_areaCtrl = null;
			BR.KillObject(_mouseInput);
			_mouseInput = null;
			_cursorCtrl = null;
			_panelBattle = null;
			PerformMng.KillMyGameObj();
			base.OnDestroy();
		}

		public static BattleDataInitializer Create(SceneBattle scene, BattleResManager resManager, Action deinitialize)
		{
			BattleDataInitializer battleDataInitializer = ScriptableObject.CreateInstance<BattleDataInitializer>();
			battleDataInitializer.ProgressRecoder = scene.ProgressRecoder;
			battleDataInitializer._hndObject = new GameObject("Battle Handler");
			battleDataInitializer.transform.parent = scene.transform;
			battleDataInitializer.ResManager = resManager;
			battleDataInitializer.OnDeinitialize = deinitialize;
			return battleDataInitializer;
		}

		public IEnumerator<float> SceneInit(Action onComplete)
		{
			BR.gLogRuntime("BattleDataInitializer.SceneInit()");
			ProgressRecoder.Progress = 0f;
			CoroutineAggregator aggregator = CoroutineAggregator.Create("BattleDataInit.SceneInit");
			aggregator.AddCoroutine(InitMap());
			aggregator.AddCoroutine(InitRoles(), 1);
			aggregator.AddCoroutine(InitCamera(), 2);
			aggregator.AddCoroutine(InitCursor(), 2);
			aggregator.AddCoroutine(InitSkill(), 3);
			aggregator.AddCoroutine(InitUI(), 4);
			aggregator.AddCoroutine(InitData(), 5);
			aggregator.AddCoroutine(ResumeGame(), 6);
			IEnumerator<float> enumerator = aggregator.ExecuteAll();
			while (enumerator.MoveNext())
			{
				ProgressRecoder.Progress = aggregator.Progress;
				yield return Timing.WaitForOneFrame;
			}
			ProgressRecoder.Progress = aggregator.Progress;
			onComplete();
			UnityEngine.Object.DestroyImmediate(aggregator);
			BR.gLogRuntimeEnd("BattleDataInitializer.SceneInit()");
		}

		public bool IsBattlePerforming()
		{
			return (bool)PerformMng && PerformMng.IsPerforming;
		}

		private IEnumerator<float> InitMap()
		{
			BR.gLogRuntime("BattleDataInitializer.InitMap()");
			CreateBattleBoard(SingletonBase<PlayerBattle>.Instance.BattleSceneID);
			_mapManager = _hndObject.AddComponent<MapManager>();
			_mapManager._mapPlanePrf = ResManager.MapPlanePrf;
			_mapManager._mapRange = ResManager.MapRange;
			_mapManager.CreateMap(new Point(17, 17), _hndObject);
			_mapManager.MapShow(isShow: false);
			_mouseInput = _hndObject.AddComponent<MouseInputer>();
			AudioRes audio = ResManager.GetAudioRes(SingletonBase<PlayerBattle>.Instance.BattlePacket.BoardData.AudioPath);
			if (audio != null)
			{
				audio.PlayCtrl.Play();
			}
			else
			{
				Log.Warn("BGM: ({0})", SingletonBase<PlayerBattle>.Instance.BattlePacket.BoardData.AudioPath);
			}
			yield return Timing.WaitForOneFrame;
			_mouseInput.Init(_mapManager);
			_mouseInput.InitSelectFrame(ResManager.BatSelectFrame);
			LogProgress("Map");
			BR.gLogRuntimeEnd("BattleDataInitializer.InitMap()");
		}

		public void CreateBattleBoard(int id)
		{
			BR.gLogRuntime("BattleDataInitializer.CreateBattleBoard(" + id + ")");
			if ((bool)_board)
			{
				UnityEngine.Object.Destroy(_board);
			}
			_board = ResManager.GetCloneBatBoard(id);
			_board.transform.parent = transform;
			_cameraColor = _board.GetComponent<BgRenderConf>().BgColor;
			if ((bool)_cameraCtrl)
			{
				_cameraCtrl.BackgroundColor = _cameraColor;
			}
			BR.gLogRuntimeEnd("BattleDataInitializer.CreateBattleBoard(" + id + ")");
		}

		private IEnumerator<float> InitRoles()
		{
			BR.gLogRuntime("BattleDataInitializer.InitRoles()");
			_timeLineMng = new TimeLineManager();
			_teamCtrl = new TeamCtrl();
			_unitManager = BattleUnitManager.Create(transform);
			_appearSetter = new AppearSetter(_mapManager, _timeLineMng, _teamCtrl);
			BbDataConverter converter = new BbDataConverter(ResManager.BoardData);
			for (int k = 0; k < converter.ObstacleInfos.Count; k++)
			{
				BattleUnit unit2 = BattleUnit.CreateObstacle();
				unit2.Deployment.Center = converter.ObstacleInfos[k].Center;
				_teamCtrl.AddMember(unit2);
				_mapManager.SetUnitToMap(unit2);
			}
			List<int> RolesID = SingletonBase<PlayerBattle>.Instance.BattlePacket.RolesID;
			string weaponModel2 = string.Empty;
			for (int j = 0; j < RolesID.Count; j++)
			{
				int num = RolesID[j];
				weaponModel2 = SingletonBase<PlayerBattle>.Instance.BattleRoles[num].WeaponModel;
				_unitManager.AddUnit(BattleUnit.CreateRoles(ResManager, num, weaponModel2));
			}
			for (int i = 0; i < _unitManager.UnitsCount; i++)
			{
				BattleUnit unit = _unitManager.GetUnit(i);
				if (unit.Property.IsAppear)
				{
					DeploymentInfo info = converter.GetRoleDeploymentInfo(unit.Property.Order);
					_appearSetter.Appear(unit, info);
				}
			}
			_timeLineMng.InitTimeLine();
			_mouseInput.InitTimeLineMgr(_timeLineMng);
			yield return Timing.WaitForOneFrame;
			LogProgress("Roles");
			BR.gLogRuntimeEnd("BattleDataInitializer.InitRoles()");
		}

		private IEnumerator<float> InitCamera()
		{
			BR.gLogRuntime("BattleDataInitializer.InitCamera()");
			GameObject tmpCamera = ResManager.BatCamera;
			_cameraCtrl = tmpCamera.GetComponent<BatCameraCtrl>();
			_cameraCtrl.transform.parent = _hndObject.transform;
			_cameraCtrl.BackgroundColor = _cameraColor;
			yield return Timing.WaitForOneFrame;
			LogProgress("Camera");
			BR.gLogRuntimeEnd("BattleDataInitializer.InitCamera()");
		}

		private IEnumerator<float> InitCursor()
		{
			BR.gLogRuntime("BattleDataInitializer.InitCursor()");
			_cursorCtrl = ResManager.Cursor;
			_cursorCtrl.transform.parent = _hndObject.transform;
			yield return Timing.WaitForOneFrame;
			LogProgress("Cursor");
			BR.gLogRuntimeEnd("BattleDataInitializer.InitCursor()");
		}

		private IEnumerator<float> InitSkill()
		{
			BR.gLogRuntime("BattleDataInitializer.InitSkill()");
			_rngCtrl = new AttackRangeCtrl(_hndObject, ResManager.AreaRngPrf);
			_areaCtrl = new SkillAreaCtrl(_hndObject, ResManager.AreaCirclePrf, ResManager.AreaRectanglePrf, _mapManager.Center);
			yield return Timing.WaitForOneFrame;
			LogProgress("Skill");
			BR.gLogRuntimeEnd("BattleDataInitializer.InitSkill()");
		}

		private IEnumerator<float> InitUI()
		{
			BR.gLogRuntime("BattleDataInitializer.InitUI()");
			ResetArenaBattleAiMode();
			_panelBattle = ResManager.BattlePanel;
			_timeLineMng.SetView(_panelBattle.UITimeLine);
			_panelBattle.ATBonus.InitAT(SingletonBase<PlayerBattle>.Instance.ATBonusDatas);
			_panelBattle.BattleHpBarCtrl.MainCamera = _cameraCtrl.camera;
			_panelBattle.IconCtrl.MainCamera = _cameraCtrl.camera;
			_panelBattle.FloatingText.MainCamera = _cameraCtrl.camera;
			if (_timeLineMng.GetFirst == null)
			{
				string log = "============ Timeline Init Fail ============ \n";
				for (int j = 0; j < _unitManager.UnitsCount; j++)
				{
					BattleUnit unit = _unitManager.GetUnit(j);
					log = $"{log} Name:{unit.Name} Order:{unit.Property.Order} IsAppear:{unit.Property.IsAppear} Hp:{unit.Property.Hp} \n";
				}
				log = $"{log} ============ Server Timeline ============ \n";
				using (Dictionary<int, RpcTimelineInfo>.Enumerator tEnu = SingletonBase<PlayerBattle>.Instance.Timeline.GetEnumerator())
				{
					while (tEnu.MoveNext())
					{
						log = $"{log} Order:{tEnu.Current.Value.order} Delay:{tEnu.Current.Value.delay} \n";
					}
				}
				Log.Error(log);
			}
			List<BattleUnit> players = _unitManager.GetAppearPlayers();
			for (int l = 0; l < players.Count; l++)
			{
				_panelBattle.UIBattleInfo.AddRole(players[l]);
				_panelBattle.SBreak.AddUnit(players[l]);
			}
			_panelBattle.UIBattleInfo.Refresh();
			List<BattleUnit> roles = _unitManager.Units;
			for (int k = 0; k < roles.Count; k++)
			{
				BattleUnit roleUnit = roles[k];
				_panelBattle.BattleHpBarCtrl.CreateHpBar(roleUnit);
				_panelBattle.IconCtrl.CreateBar(roleUnit);
				if (roleUnit.GameTeam == EnTeam.Player)
				{
					_panelBattle.Result.TeamMenu.AddUnit(roleUnit);
				}
				if (roleUnit.Property.IsAppear)
				{
					_panelBattle.IconCtrl.UpdateStatus(roleUnit);
				}
			}
			List<BattleUnit> tmp = new List<BattleUnit>();
			for (int i = 0; i < _unitManager.UnitsCount; i++)
			{
				if (_unitManager.GetUnit(i).GameTeam == EnTeam.Player)
				{
					tmp.Add(_unitManager.GetUnit(i));
				}
			}
			_panelBattle.ChangeRole.Init(tmp);
			_panelBattle.Hide();
			yield return Timing.WaitForOneFrame;
			_mouseInput.InitTargetCheck(_panelBattle.TargetCheck);
			LogProgress("UI");
			BR.gLogRuntimeEnd("BattleDataInitializer.InitUI()");
		}

		private void ResetArenaBattleAiMode()
		{
			if (SingletonBase<PlayerBattle>.Instance.BattlePacket.CloseAiMode)
			{
				SingletonBase<PlayerBattle>.Instance.AiMode = BattleAiMode.None;
			}
		}

		private IEnumerator<float> InitData()
		{
			BR.gLogRuntime("BattleDataInitializer.InitData()");
			PerformMng = GameObjectUtil.CreateAndAddComponent<PerformManager>();
			PerformMng.transform.parent = _hndObject.transform;
			BattleData = new StateUserData();
			BattleData.Add("ResManager", ResManager);
			BattleData.Add("MapManager", _mapManager);
			BattleData.Add("TimeLineManager", _timeLineMng);
			BattleData.Add("TeamCtrl", _teamCtrl);
			BattleData.Add("UnitManager", _unitManager);
			BattleData.Add("AppearSetter", _appearSetter);
			BattleData.Add("CameraCtrl", _cameraCtrl);
			BattleData.Add("MouseInputer", _mouseInput);
			BattleData.Add("CursorCtrl", _cursorCtrl);
			BattleData.Add("PanelBattle", _panelBattle);
			BattleData.Add("SkillAreaCtrl", _areaCtrl);
			BattleData.Add("AttackRangeCtrl", _rngCtrl);
			BattleData.Add("PerformMng", PerformMng);
			BattleData.Add("ConditionParams", new ConditionParams(), bEraseAble: true);
			BattleData.Add("HandlerFactory", new HandlerFactory(BattleData), bEraseAble: true);
			BattleData.Add("Deinitialize", new Action(Deinitialize));
			_unitManager.InitBehaviour(BattleData);
			yield return Timing.WaitForOneFrame;
			LogProgress("Data");
			BR.gLogRuntimeEnd("BattleDataInitializer.InitData()");
		}

		private void Deinitialize()
		{
			if (OnDeinitialize != null)
			{
				OnDeinitialize();
			}
			SingletonBase<PlayerBattle>.Instance.EndReward();
		}

		private IEnumerator<float> ResumeGame()
		{
			BR.gLogRuntime("BattleDataInitializer.ResumeGame()");
			if (SingletonBase<PlayerBattle>.Instance.IsResume)
			{
				ResumeGameStart();
				LogProgress("Game Resume!!");
			}
			yield return Timing.WaitForOneFrame;
			BR.gLogRuntimeEnd("BattleDataInitializer.ResumeGame()");
		}

		private void ResumeGameStart()
		{
			List<BattleUnit> appearEnemys = _unitManager.GetAppearEnemys();
			List<BattleUnit> appearPlayers = _unitManager.GetAppearPlayers();
			for (int i = 0; i < appearEnemys.Count; i++)
			{
				ResumeUnitAllDatas(appearEnemys[i], appearPlayers);
			}
			for (int j = 0; j < appearPlayers.Count; j++)
			{
				ResumeUnitAllDatas(appearPlayers[j], appearEnemys);
			}
			_panelBattle.Show();
			if (_timeLineMng.GetFirst != null)
			{
				_cameraCtrl.Target = _timeLineMng.GetFirst.Doll.CameraHP;
				_panelBattle.UIBattleInfo.Focus(_timeLineMng.GetFirst);
			}
			else
			{
				_cameraCtrl.Target = appearPlayers[0].Doll.CameraHP;
			}
			_cameraCtrl.ChangeState(EnBCState.NVLinearState);
			ResumeSbreak();
		}

		private void ResumeUnitAllDatas(BattleUnit unit, List<BattleUnit> targets)
		{
			unit.Doll.gameObject.SetGoActive(bActive: true);
			unit.Doll.LookAt(GetClosest(unit, targets));
			if (unit.IsDeath)
			{
				unit.Doll.PlayDead();
			}
			ResumeSpell(unit);
			ResumeStatus(unit);
		}

		private Vector3 GetClosest(BattleUnit unit, List<BattleUnit> targets)
		{
			Vector3 result = Vector3.zero;
			float num = 9999f;
			for (int i = 0; i < targets.Count; i++)
			{
				float num2 = Vector3.Distance(unit.DollPos, targets[i].DollPos);
				if (num2 < num)
				{
					num = num2;
					result = targets[i].DollPos;
				}
			}
			return result;
		}

		private void ResumeSpell(BattleUnit unit)
		{
			if (unit.Property.Data.spellingInfo != null)
			{
				SkillInfo skillInfo2 = (unit.CurrSelectSkill = GetSkillInfo(unit.Property.Data.spellingInfo.skillId));
				SkillAreaSpec areaSpec = new SkillAreaSpec(unit, _unitManager);
				_areaCtrl.CreateArea(BattleData, areaSpec);
				_areaCtrl.CurrentArea.Mask = ((!skillInfo2.TargetInfo.CastEnemy) ? EnMask.BeSupport : EnMask.BeAttack);
				_areaCtrl.CurrentArea.StopMask();
				if (unit.Property.Data.spellingInfo.targetPoint == null)
				{
					_areaCtrl.CurrentArea.Target = FindOrderUnit(_unitManager.Units, unit.Property.Data.spellingInfo.targetBattleOrder);
				}
				else
				{
					_areaCtrl.CurrentArea.Target = _mapManager.GetTile(unit.Property.Data.spellingInfo.targetPoint);
				}
				_areaCtrl.KeepArea();
				unit.AddSpellFx(_unitManager.FxSpell.GetSpellFx(skillInfo2.Element, unit.BodyType));
				unit.CurrSelectSkill = null;
			}
		}

		private void ResumeStatus(BattleUnit unit)
		{
			_panelBattle.IconCtrl.UpdateStatus(unit);
			BattleUtil.SyncUnitStatusFx(unit);
		}

		private void ResumeSbreak()
		{
			if (_timeLineMng.GetFirst != null)
			{
				_timeLineMng.GetFirst.IsSBreak = SingletonBase<PlayerBattle>.Instance.IsSbreaking;
			}
		}

		private SkillInfo GetSkillInfo(int id)
		{
			return RTDesignUtil.SkillForm.GetSkillInfo(id, bClone: true);
		}

		private BattleUnit FindOrderUnit(List<BattleUnit> units, int order)
		{
			for (int i = 0; i < units.Count; i++)
			{
				if (units[i].Property.Order == order)
				{
					return units[i];
				}
			}
			Log.Error("null target of Order: " + order);
			return null;
		}

		private IEnumerator<float> WaitForSecond()
		{
			BR.gLogRuntime("BattleDataInitializer.WaitForSecond()");
			GC.Collect();
			float time = Time.time;
			while (Time.time - time < 0.05f)
			{
				yield return Timing.WaitForOneFrame;
			}
			LogProgress("WaitFor Second");
			BR.gLogRuntimeEnd("BattleDataInitializer.WaitForSecond()");
		}

		private void LogProgress(string comment)
		{
			if (isLog)
			{
			}
		}
	}
}
