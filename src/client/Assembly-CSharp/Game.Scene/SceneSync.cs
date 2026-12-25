using System.Collections.Generic;
using Game.BiliSdk;
using Game.Common;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Core.Scene;
using Game.Player.Dungeon;
using Game.Player.General;
using Game.Player.Quest;
using MovementEffects;
using TitanConsole;
using UnityEngine;

namespace Game.Scene
{
	public sealed class SceneSync : MainSceneBase
	{
		private interface ISwitchSceneModule
		{
			void Switch();
		}

		private class SwitchToDungeon : ISwitchSceneModule
		{
			public void Switch()
			{
				SingletonBase<PlayerDungeon>.Instance.Reconnect();
			}
		}

		private class SwitchToExploration : ISwitchSceneModule
		{
			public void Switch()
			{
				BR.GSceneMgr.SwitchScene("exploration", showLoading: true, 1f);
			}
		}

		private const float _LOAD_DESIGN_PROGRESS_PROPORTION = 0.15f;

		private const float _LOAD_GLOBAL_PROGRESS_PROPORTION = 0.15f;

		private float _mfNextWarnTime;

		protected override void OnSceneAwake()
		{
		}

		protected override void OnSceneStart()
		{
			Timing.RunCoroutine(SyncProcedure());
		}

		protected override void OnSceneUpdate()
		{
		}

		protected override void OnSceneEnabled()
		{
		}

		protected override void OnSceneDisabled()
		{
		}

		protected override void OnSceneDestroy()
		{
		}

		protected override void OnSceneSwitched()
		{
		}

		private IEnumerator<float> SyncProcedure()
		{
			BiliApis.GameEvent(GameEvent.WaitDesign);
			while (BR.GRTDesignMgr.IsLoading)
			{
				base.ProgressRecoder.Progress = BR.GRTDesignMgr.Progress * 0.15f;
				if (Time.realtimeSinceStartup > _mfNextWarnTime)
				{
					Debug.LogWarning("Waiting design : " + BR.GRTDesignMgr.OutputWaitingFormsName());
					_mfNextWarnTime = Time.realtimeSinceStartup + 5f;
				}
				yield return Timing.WaitForOneFrame;
			}
			base.ProgressRecoder.Progress = 0.15f;
			if (BR.GRTDesignMgr.Error != null)
			{
				Debug.LogError("SceneSync:SyncProcedure: " + BR.GRTDesignMgr.Error);
				CommonUtil.ShowErrorMsgAndReturnInit(1);
				yield break;
			}
			base.ProgressRecoder.Progress = 0.3f;
			IEnumerator<float> enumerator = SyncUtil.SyncWithServer();
			while (enumerator.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			OnSyncProcedureFinished();
		}

		private void OnSyncProcedureFinished()
		{
			InitConsole();
			CheckDesignTimestamps();
			BiliApis.GameEvent(GameEvent.CyStartGame);
			SyncUtil.BiliStartGame();
			SyncUtil.UJMarsStartGame();
			ISwitchSceneModule switchSceneModule = GetSwitchSceneModule();
			switchSceneModule.Switch();
		}

		private void InitConsole()
		{
			TitanConsole.Console.instance.SetOpenable(SingletonBase<PlayerGeneral>.Instance.ConsoleEnabled);
		}

		private void CheckDesignTimestamps()
		{
			using (Dictionary<string, int>.Enumerator enumerator = SingletonBase<PlayerGeneral>.Instance.DesignTimeStamps.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!BR.GRTDesignMgr.CheckFormTimeStamp(enumerator.Current.Key, enumerator.Current.Value))
					{
						Debug.LogWarning($"SceneSync: CheckDesignTimestamps: Mismatched timestamp detected in design form '{enumerator.Current.Key})");
						break;
					}
				}
			}
		}

		private bool CheckNeedDownloadAllPatch()
		{
			ConfigPatch config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigPatch>();
			if (!config.DownloadAllPatch)
			{
				return false;
			}
			bool passNewbieBattle = ClientPrefs.DOWNLOAD_VERSION_SETTING.PassNewbieBattle;
			bool everDownloadAllPatch = ClientPrefs.DOWNLOAD_VERSION_SETTING.EverDownloadAllPatch;
			if (!passNewbieBattle && !everDownloadAllPatch)
			{
				QuestStatus status = QuestUtil.GetStatus(9063);
				Debug.Log("newbieBattleQuest:" + status);
				if (status == QuestStatus.Completed)
				{
					ClientPrefs.DOWNLOAD_VERSION_SETTING.PassNewbieBattle = true;
					CommonUtil.ShowErrorMsgAndReturnInit(10);
					return true;
				}
			}
			return false;
		}

		private ISwitchSceneModule GetSwitchSceneModule()
		{
			CheckpointId checkpointId = SingletonBase<PlayerGeneral>.Instance.CheckpointId;
			if (BR.GDeveLog)
			{
				Debug.Log("SceneSync:GetSwitchSceneModule: Current checkpoint is " + checkpointId);
			}
			switch (checkpointId)
			{
			case CheckpointId.Dungeon:
			case CheckpointId.DungeonBattle:
			case CheckpointId.DungeonCamping:
			case CheckpointId.DungeonSimpleBattle:
				return new SwitchToDungeon();
			default:
				return new SwitchToExploration();
			}
		}
	}
}
