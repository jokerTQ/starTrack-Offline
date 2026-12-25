using System;
using Game.Common.Button;
using Game.Gui.Component.Common;
using Game.Player.Arena;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIHistoryPageItem : UIPageItemBase
	{
		private Action<string> onClickFightAgainBtnCB;

		[SerializeField]
		private UIHistoryCha leftCha;

		[SerializeField]
		private UIHistoryCha rightCha;

		[SerializeField]
		private ConfirmBtn battleBtn;

		public void Init()
		{
			battleBtn.Init();
			battleBtn.AddOnClickBtnCB(CbOnClickFightAgainBtn);
		}

		public void SetContent(FightRecord fightRecord)
		{
			leftCha.SetContent(fightRecord.l_player, fightRecord.result == 1);
			rightCha.SetContent(fightRecord.r_player, fightRecord.result != 1);
		}

		public void AddOnClickFightAgainBtnCB(Action<string> callback)
		{
			onClickFightAgainBtnCB = (Action<string>)Delegate.Combine(onClickFightAgainBtnCB, callback);
		}

		private void CbOnClickFightAgainBtn()
		{
			string empty = string.Empty;
			empty = ((!leftCha.IsPlayerSelf) ? leftCha.PlayerUID : rightCha.PlayerUID);
			if (onClickFightAgainBtnCB != null)
			{
				onClickFightAgainBtnCB(empty);
			}
		}
	}
}
