using System.Collections.Generic;
using Game.Battle.Board;
using Game.Battle.Cameras;
using Game.Battle.Role;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;
using Game.Res.Audio;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.FSM.States
{
	public class GameWinState : BattleSimpleState
	{
		public GameWinState(StateMachineBase machine)
			: base(machine)
		{
		}

		protected override void OnEnter()
		{
			if (SingletonBase<PlayerBattle>.Instance.HasNext)
			{
				ShowResult();
				return;
			}
			BbDataConverter bbDataConverter = new BbDataConverter(ResManager.BoardData);
			List<BattleUnit> victoryMember = _unitManager.VictoryMember;
			for (int i = 0; i < victoryMember.Count; i++)
			{
				victoryMember[i].Doll.transform.position = _mapManager.GetTilePosition(bbDataConverter.VictoryInfos[i].Center);
				victoryMember[i].Doll.transform.rotation = Quaternion.Euler(bbDataConverter.VictoryInfos[i].Direction);
				victoryMember[i].Doll.PlayVictory(i == 0);
			}
			_panelBattle.GameWinHide();
			_cameraCtrl.ClipName = "victory";
			_cameraCtrl.OnAnimateEnd = ShowResult;
			_cameraCtrl.ChangeState(EnBCState.VictoryState);
			_cameraCtrl.transform.position = Vector3.zero;
			PlayWinAudio();
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnLeave()
		{
		}

		private void PlayWinAudio()
		{
			AudioRes winAudioRes = ResManager.WinAudioRes;
			if (winAudioRes != null)
			{
				winAudioRes.PlayCtrl.Play();
			}
			else
			{
				Log.Warn("Bgm: Game Win Audio doesn't exist!");
			}
		}

		private void ShowResult()
		{
			Time.timeScale = 1f;
			if (SingletonBase<PlayerBattle>.Instance.RewardData == null)
			{
				Deinitialize();
				return;
			}
			_panelBattle.Result.gameObject.SetGoActive(bActive: true);
			ResultData resultData = new ResultData(_unitManager.Units);
			_panelBattle.Result.SepithMenu.Init();
			_panelBattle.Result.Rate = resultData.Rate;
			_panelBattle.Result.TeamMenu.ResultData = resultData;
			_panelBattle.Result.SepithMenu.SetData(resultData);
			_panelBattle.Result.ItemMenu.SetData(resultData);
			_panelBattle.Result.OnFinish = OnResultEnd;
			_panelBattle.Result.Play();
		}

		private void OnResultEnd()
		{
			_panelBattle.Result.OnFinish = null;
			Deinitialize();
		}
	}
}
