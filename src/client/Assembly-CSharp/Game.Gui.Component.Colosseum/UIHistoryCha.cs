using System;
using Game.Common;
using Game.Core.Common;
using Game.Player.Arena;
using Game.Player.General;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	[Serializable]
	public class UIHistoryCha
	{
		[SerializeField]
		private UISprite chaSprite;

		[SerializeField]
		private UILabel rankLabel;

		[SerializeField]
		private UILabel battleLabel;

		[SerializeField]
		private UILabel winLoseLabel;

		[SerializeField]
		private UILabel psnIDLabel;

		[SerializeField]
		private UISprite selfBgSprite;

		private string playerUID = string.Empty;

		private bool isPlayerSelf;

		public string PlayerUID => playerUID;

		public bool IsPlayerSelf => isPlayerSelf;

		public void SetContent(ArenaPlayerInfo arenaData, bool isWin)
		{
			playerUID = arenaData.uid;
			isPlayerSelf = playerUID == SingletonBase<PlayerGeneral>.Instance.Uid;
			selfBgSprite.enabled = isPlayerSelf;
			if (isWin)
			{
				winLoseLabel.text = "Win";
			}
			else
			{
				winLoseLabel.text = "Lose";
			}
			rankLabel.text = $"{arenaData.playername}";
			battleLabel.text = arenaData.tbp.ToString();
			string text = CommonUtil.PName(arenaData.ptype, arenaData.pid);
			psnIDLabel.text = text;
			RoleData roleData = null;
			for (int i = 1; i < arenaData.teams.Count + 1; i++)
			{
				if (arenaData.teams.ContainsKey(i.ToString()))
				{
					roleData = arenaData.teams[i.ToString()];
					break;
				}
			}
			AtlasUtil.LoadAtlas(roleData.Portrait110, chaSprite);
		}
	}
}
