using System.Collections.Generic;
using Dungeon2;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Gui.Panel;
using Game.Player.Battle;
using Game.Player.Dungeon;
using Game.Player.General;
using Game.Player.Role;
using Game.Utility;
using MovementEffects;
using UnityEngine;

namespace Game.Scene
{
	public class SceneDungeon2 : MainSceneBase
	{
		private SubSceneFloor _floor;

		private SceneBattle _battle;

		private IEnumerator<float> _waitingForBattleLoading;

		protected override void OnSceneCreate()
		{
			AddToScenePanel("panel_main_chat", PanelAnchor.Center, activeWhenStart: true);
		}

		protected override void OnSceneAwake()
		{
			SingletonBase<DungeonManager>.Touch();
			_floor = GetSubScene("floor") as SubSceneFloor;
			_battle = GetSubScene("battle") as SceneBattle;
			_battle.Init();
		}

		protected override void OnSceneStart()
		{
		}

		protected override void OnSceneUpdate()
		{
		}

		protected override void OnSceneEnabled()
		{
			SingletonBase<PlayerBattle>.Instance.Event.AddListener(2, OnBattleStart);
			SingletonBase<PlayerBattle>.Instance.Event.AddListener(9, OnBattleFinish);
			StartGame();
		}

		protected override void OnSceneDisabled()
		{
			SingletonBase<PlayerBattle>.Instance.Event.RemoveListener(2, OnBattleStart);
			SingletonBase<PlayerBattle>.Instance.Event.RemoveListener(9, OnBattleFinish);
			LeaveGame();
		}

		protected override void OnSceneDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				_floor = null;
				GlobalFunc.DestroyAndGC(SingletonBase<DungeonManager>.Instance.gameObject);
			}
		}

		private void StartGame()
		{
			Initialize();
		}

		private void LeaveGame()
		{
		}

		private void Initialize()
		{
			CoroutineAggregator coroutineAggregator = CoroutineAggregator.Create("SceneDungeon2.PreloadSubsceneSource");
			coroutineAggregator.AddCoroutine(WaitSceneLoading(_floor));
			coroutineAggregator.AddCoroutine(WaitBuildFloor(), 1);
			coroutineAggregator.AddCoroutine(WaitFloorSwitchDone(), 2);
			Timing.RunCoroutine(coroutineAggregator.ExecuteAll(), GetInstanceID());
		}

		private IEnumerator<float> WaitSceneLoading(SubSceneBase subscene)
		{
			subscene.Preload();
			while (subscene.ProgressRecoder.IsLoading)
			{
				base.ProgressRecoder.Progress = subscene.ProgressRecoder.Progress * 0.5f;
				yield return Timing.WaitForOneFrame;
			}
			base.ProgressRecoder.Progress = 0.5f;
			DebugTool.Log($"*** subscene: {subscene.SceneName} load done");
		}

		private IEnumerator<float> WaitBuildFloor()
		{
			_floor.BuildStage();
			float beginProgress = base.ProgressRecoder.Progress;
			while (_floor.ProgressRecoder.IsLoading)
			{
				base.ProgressRecoder.Progress = beginProgress + _floor.ProgressRecoder.Progress * 0.5f;
				yield return Timing.WaitForOneFrame;
			}
			DebugTool.Log("***Floor Build Complete");
		}

		private IEnumerator<float> WaitFloorSwitchDone()
		{
			SwitchSubScene("floor", showLoading: false);
			while (!_floor.ProgressRecoder.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			DebugTool.Log("***Switch To Floor Done");
			LaunchScene();
		}

		public IEnumerator<float> WaitSceneAvailable()
		{
			while (IsSubSceneSwitching())
			{
				yield return Timing.WaitForOneFrame;
			}
			if (base.CurSubScene != null && base.CurSubScene.SceneName == "battle")
			{
				SceneBattle battle = GetSubScene<SceneBattle>();
				while (battle.IsBattlePerforming())
				{
					yield return Timing.WaitForOneFrame;
				}
			}
		}

		private void OnBattleStart(BattleEvent obj)
		{
			AddSwitchSubSceneEvent("battle", BattleToFloor);
			PreloadAndSwitchSubScene("battle", "panel_loading_split01");
			BR.GPanelMgr.RegPureNeedShow("Dungeon");
			_battle.ProgressRecoder.Reset();
			_waitingForBattleLoading = WaitBattleLoading();
			Timing.RunCoroutine(_waitingForBattleLoading, GetInstanceID(), "_waitingForBattleLoading");
			PanelChat panel = BR.GCorePanelMgr.GetPanel<PanelChat>("panel_main_chat");
			panel.isDungeonChatNeedOpen = panel.ChatRoomType == PanelChat.ShowType.MiniDungeon;
			SingletonBase<DungeonManager>.Instance.HideAllPanel();
		}

		private void OnBattleFinish(BattleEvent evt)
		{
			LaunchScene();
			SceneBattle subScene = GetSubScene<SceneBattle>();
			subScene.ReleaseBattleResource();
			if (SingletonBase<PlayerBattle>.Instance.IsGameWin)
			{
				SingletonBase<DungeonManager>.Instance.ResetEnemyKilledCount();
			}
			SingletonBase<DungeonManager>.Instance.UpdatePanelUI();
			Timing.RunCoroutine(DisplayLog());
			SingletonBase<DungeonManager>.Instance.ShowAllPanel();
		}

		private IEnumerator<float> DisplayLog()
		{
			if (SingletonBase<PlayerBattle>.Instance.IsRetreat)
			{
				DungeonMessageLog msgLog = new DungeonMessageLog(1, 680021);
				yield return Timing.WaitForSeconds(1f);
				SingletonBase<DungeonManager>.Instance.AddInstantLog(msgLog);
			}
			else
			{
				if (!SingletonBase<PlayerBattle>.Instance.IsGameWin)
				{
					yield break;
				}
				Reward reward = SingletonBase<PlayerBattle>.Instance.RewardData;
				if (reward == null)
				{
					yield break;
				}
				DungeonMessageLog msgLog = new DungeonMessageLog(1, 680020);
				yield return Timing.WaitForSeconds(1f);
				SingletonBase<DungeonManager>.Instance.AddInstantLog(msgLog);
				foreach (int itemId in reward.items.Keys)
				{
					msgLog = new DungeonMessageLog(3, 680009, itemId, reward.items[itemId]);
					SingletonBase<DungeonManager>.Instance.AddInstantLog(msgLog);
				}
				foreach (int index in reward.exps.Keys)
				{
					if (reward.exps[index][0].oldLv != reward.exps[index][0].newLv)
					{
						RoleData roleData = SingletonBase<PlayerRole>.Instance.GetRoleInTeam(SingletonBase<PlayerBattle>.Instance.TeamRoles, index);
						msgLog = new DungeonMessageLog(5, 680022, roleData.id, reward.exps[index][0].newLv);
						SingletonBase<DungeonManager>.Instance.AddInstantLog(msgLog);
					}
				}
			}
		}

		private void BattleToFloor(SceneEvent evt)
		{
			RemoveSwitchSubSceneEvent("battle", BattleToFloor);
			if (!SingletonBase<PlayerBattle>.Instance.HasNextBattle())
			{
				SwitchSubScene("floor", showLoading: true);
			}
		}

		private IEnumerator<float> WaitBattleLoading()
		{
			while (!_battle.ProgressRecoder.IsPreloadDone || _battle.ProgressRecoder.Progress < 1f)
			{
				if (_battle.IsPreloadDone)
				{
					_battle.ProgressRecoder.IsPreloadDone = true;
					_battle.ProgressRecoder.Progress = 1f;
					yield return Timing.WaitForOneFrame;
				}
				yield return Timing.WaitForOneFrame;
			}
			BR.GPanelMgr.UnRegPureNeedShow("Dungeon");
			Timing.KillCoroutines(GetInstanceID(), "_waitingForBattleLoading");
			_waitingForBattleLoading = null;
			_battle.LaunchScene();
			if (!base.ProgressRecoder.IsDone)
			{
				LaunchScene();
			}
		}

		private IEnumerator<float> UpdateLoadingProcess(PanelLoadingBase loading)
		{
			float progress = _battle.ProgressRecoder.Progress;
			while (progress < 1f)
			{
				progress = Mathf.Clamp(_battle.ProgressRecoder.Progress, progress, 1f);
				loading.UpdateProgressBar(progress);
				yield return Timing.WaitForOneFrame;
			}
			while (!loading.RunDone() || IsSubSceneSwitching())
			{
				yield return Timing.WaitForOneFrame;
			}
			BR.GCorePanelMgr.ClosePanel(loading.name);
		}

		public void ReloadSubScene()
		{
			SingletonBase<PlayerBattle>.Instance.IsUnlimited = false;
			if (SingletonBase<PlayerGeneral>.Instance.CheckpointId == CheckpointId.DungeonBattle)
			{
				if (base.CurSubScene != null)
				{
					if (base.CurSubScene.SceneName == "battle")
					{
						(base.CurSubScene as SceneBattle).InBattleReconnectDo();
					}
					else
					{
						AddSwitchSubSceneEvent("battle", BattleToFloor);
						PreloadAndSwitchSubScene("battle", "panel_loading_split01");
					}
				}
				SingletonBase<DungeonManager>.Instance.HideAllPanel();
			}
			else if (!(base.CurSubScene == null) && base.CurSubScene.SceneName == "battle")
			{
				OnBattleFinish(new BattleEvent());
			}
		}
	}
}
