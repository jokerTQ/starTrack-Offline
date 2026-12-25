using System;
using Game.Battle.Common;
using Game.Battle.FSM;
using Game.Battle.Res;
using Game.Common;
using Game.Core.Common;
using Game.Core.Scene;
using Game.Design;
using Game.Player.Battle;
using Game.Player.Gm;
using Game.Player.Quest;
using MovementEffects;
using UnityEngine;

namespace Game.Scene
{
	public class SceneBattle : SubSceneBase
	{
		private const int c_not_use_bbid = -1;

		private BattleResManager _ResManager;

		private BattleDataInitializer _Initializer;

		private BattleStateMachine _battleFSM;

		private bool _mbReconnReset;

		private static SceneBattle _inst;

		private int _mGMCmdBBId = -1;

		private BattleResManager ResManager { get; set; }

		private BattleDataInitializer Initializer
		{
			get
			{
				return _Initializer;
			}
			set
			{
				if (_Initializer != value)
				{
					BR.KillObject(_Initializer, bUseImmediate: true);
					_Initializer = value;
				}
			}
		}

		public override string SceneName => "battle";

		public bool IsPreloadDone
		{
			get
			{
				if (!ResManager)
				{
					return false;
				}
				return ResManager.IsCompleteLoad;
			}
		}

		public static SceneBattle FInstanced => _inst;

		public void Init()
		{
			_inst = this;
			if (SingletonBase<BattleResManager>.FInstanced == null)
			{
				BattleResManager.Create();
			}
			ResManager = SingletonBase<BattleResManager>.FInstanced;
		}

		public void ReleaseBattleResource()
		{
			if ((bool)Initializer)
			{
				Initializer = null;
			}
			if ((bool)ResManager)
			{
				ResManager.ReleaseOneBattleRes();
			}
			BR.KillObject(_battleFSM);
			_battleFSM = null;
		}

		public bool IsBattlePerforming()
		{
			return (bool)Initializer && Initializer.IsBattlePerforming();
		}

		internal void InBattleReconnectDo()
		{
			_mbReconnReset = true;
		}

		public void CancelCurrentState()
		{
			if ((bool)_battleFSM)
			{
				_battleFSM.CurrentStateDoCancel();
			}
		}

		protected override void OnSceneAwake()
		{
			Init();
		}

		protected override void OnSceneStart()
		{
		}

		protected override void OnSceneUpdate()
		{
			if (Input.GetKeyUp(KeyCode.V) && !SingletonBase<PlayerBattle>.Instance.vLocked)
			{
				SingletonBase<PlayerGm>.Instance.SendServerGmCmd("battle end");
			}
			if (_battleFSM != null)
			{
				_battleFSM.Update();
			}
		}

		protected override void OnSceneEnabled()
		{
			BR.gLogRuntime("SceneBattle.OnSceneEnabled()");
			SingletonBase<PlayerBattle>.Instance.Event.AddNotExistListener(65535, RpcError);
			Initializer = BattleDataInitializer.Create(this, ResManager, base.SwitchSubScene);
			Timing.RunCoroutine(Initializer.SceneInit(OnInitComplete));
			SingletonBase<PlayerBattle>.Instance.SetIsLoadBattle(isLoadBattle: true);
			SingletonBase<PlayerGm>.Instance.Event.AddNotExistListener(255, OnGMCmd);
		}

		protected override void OnSceneDisabled()
		{
			if (_mbReconnReset)
			{
				ReleaseBattleResource();
				_mbReconnReset = false;
			}
			Initializer = null;
			BR.KillObject(_battleFSM);
			_battleFSM = null;
			GlobalTutorialCtrl.FAllowBattleClick = false;
			SingletonBase<PlayerBattle>.Instance.Event.RemoveExistListener(65535, RpcError);
			SingletonBase<PlayerGm>.Instance.Event.RemoveExistListener(255, OnGMCmd);
		}

		protected override void OnSceneSwitched()
		{
		}

		protected override void OnScenePreload()
		{
			SingletonBase<PlayerBattle>.Instance.Event.Dispatch(65533, new BattleEvent());
			ResManager.PrepareBattle(OnUpdatePreloadProgress);
		}

		protected override void OnSceneDestroy()
		{
			ReleaseBattleResource();
			_inst = null;
			ResManager = null;
		}

		private void OnUpdatePreloadProgress(float progress)
		{
			base.ProgressRecoder.Progress = progress;
		}

		private void OnInitComplete()
		{
			_battleFSM = BattleStateMachine.Create(Initializer.BattleData);
			BR.gLogRuntimeEnd("SceneBattle.OnSceneEnabled()");
			if ((bool)SingletonBase<PlayerBattle>.FInstanced && SingletonBase<PlayerBattle>.FInstanced.IsResume && RTDesignUtil.TutorialQuestSkip.SkipMobIDs.Contains(SingletonBase<PlayerBattle>.FInstanced.BattlePacket.MobGroupID))
			{
				if ((bool)CTutorialTriggerQuestHnd.FInstanced && CTutorialTriggerQuestHnd.FInstanced.IsBtnClickable())
				{
					CTutorialTriggerQuestHnd.FInstanced.OnBtnClick();
					BR.gLogRuntimeEnd("自動完成戰鬥教學");
				}
				else
				{
					GlobalTutorialCtrl.FAllowBattleClick = true;
					BR.gLogRuntimeEnd("放任玩家戰鬥");
				}
			}
		}

		private void RpcError(BattleEvent e)
		{
			BattleRpcErrorEventArgs battleRpcErrorEventArgs = (BattleRpcErrorEventArgs)e.EventArg;
			if (battleRpcErrorEventArgs.Errno == BattleRpcErrno.DataNotMatch)
			{
				SingletonBase<PlayerBattle>.Instance.SendErrorDataInfo();
				BR.GSceneMgr.ShowConfirmMsg(2000132, delegate
				{
					SingletonBase<PlayerBattle>.Instance.ResetCheckpoint();
					SingletonBase<PlayerBattle>.Instance.Event.AddNotExistListener(22, Reset);
				});
			}
		}

		private void Reset(BattleEvent e)
		{
			SingletonBase<PlayerBattle>.Instance.Event.RemoveExistListener(22, Reset);
			BattleResetCheckpointEventArgs battleResetCheckpointEventArgs = (BattleResetCheckpointEventArgs)e.EventArg;
			if (battleResetCheckpointEventArgs.Success)
			{
				CommonUtil.ShowErrorMsgAndReturnInit(2000133);
			}
			else
			{
				CommonUtil.RestartGame();
			}
		}

		private void ReturnInit()
		{
			CommonUtil.ShowErrorMsgAndReturnInit(2000132);
		}

		private void OnGMCmd(GmEvent e)
		{
			ClientGmCmdExecEventArgs clientGmCmdExecEventArgs = e.EventArgs as ClientGmCmdExecEventArgs;
			if (clientGmCmdExecEventArgs.Cmd == "battleboard")
			{
				_mGMCmdBBId = Convert.ToInt32(clientGmCmdExecEventArgs.Inputs[0]);
				ResManager.AppendArtBoard(_mGMCmdBBId, DoInitCreateBB);
			}
			if (clientGmCmdExecEventArgs.Cmd == "battlelog")
			{
				ResManager.LogInfo(base.ProgressRecoder.IsPreloadDone, base.ProgressRecoder.Progress);
			}
		}

		private void DoInitCreateBB()
		{
			Initializer.CreateBattleBoard(_mGMCmdBBId);
			_mGMCmdBBId = -1;
		}
	}
}
