using Game.Battle.TargetHandler;
using Game.Battle.TargetHandler.Handler;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;
using Game.Res.Audio;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.FSM.States
{
	public class GameLoseState : HandlerStateBase
	{
		protected class EnHook : Hook
		{
			public const int OnClick = 1;
		}

		public GameLoseState(StateMachineBase machine)
			: base(machine)
		{
			AddHandler(1, EnHandler.RPCHandler);
		}

		protected override void OnEnter()
		{
			Time.timeScale = 1f;
			_panelBattle.SBreak.IsOrder = false;
			_panelBattle.ContinueMenu.OnClickCB = OnClick;
			_panelBattle.ContinueMenu.Show();
			PlayLoseAudio();
		}

		protected override void OnUpdate()
		{
			base.OnUpdate();
		}

		protected override void OnLeave()
		{
			base.OnLeave();
		}

		protected override void OnHandleCB()
		{
		}

		private void OnClick(bool value)
		{
			_panelBattle.ContinueMenu.OnClickCB = null;
			if (value)
			{
				Time.timeScale = 1.15f;
				base.Request = new HandlerRequest();
				base.Request.RPCType = RPCType.Continue;
				base.Request.OnHandleCB = OnHandleCB;
				base.Request.OnRPCEndCB = OnRPCEndCB;
				ExcuteHandler(1);
			}
			else
			{
				Deinitialize();
			}
		}

		private void OnRPCEndCB()
		{
			PlayGameAudio();
			StartPerform();
		}

		private void PlayLoseAudio()
		{
			AudioRes loseAudioRes = ResManager.LoseAudioRes;
			if (loseAudioRes != null)
			{
				loseAudioRes.PlayCtrl.Play();
			}
			else
			{
				Log.Warn("Bgm: LoseAudio doesn't exist!");
			}
		}

		private void PlayGameAudio()
		{
			AudioRes audioRes = ResManager.GetAudioRes(SingletonBase<PlayerBattle>.Instance.BattlePacket.BoardData.AudioPath);
			if (audioRes != null)
			{
				audioRes.PlayCtrl.Play();
				return;
			}
			Log.Warn("BGM: ({0})", SingletonBase<PlayerBattle>.Instance.BattlePacket.BoardData.AudioPath);
		}
	}
}
