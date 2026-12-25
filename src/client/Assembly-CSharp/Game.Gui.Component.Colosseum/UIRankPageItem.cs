using System.Collections.Generic;
using Game.Common;
using Game.Common.Button;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.Arena;
using Game.Player.Role;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIRankPageItem : UIPageItemBase
	{
		[SerializeField]
		private UILabel nameLabel;

		[SerializeField]
		private UILabel forceLabel;

		[SerializeField]
		private UILabel scoreLabel;

		[SerializeField]
		private UILabel psnIDLabel;

		[SerializeField]
		private ConfirmBtn visitBtn;

		[SerializeField]
		private UISprite[] chaIconSprites;

		[SerializeField]
		private UISprite[] chaIconAvatarBack;

		[SerializeField]
		private GameObject selfBGObj;

		[SerializeField]
		private GameObject topBezel;

		[SerializeField]
		private List<RoleData> roleList;

		[SerializeField]
		private UIButton[] _roleBtns;

		private ArenaPlayerInfo adata;

		public void Init()
		{
			if (visitBtn != null)
			{
				visitBtn.Init();
			}
			else
			{
				Log.Warn("visitBtn = null. gameObject : " + base.gameObject.name);
			}
			for (int i = 0; i < _roleBtns.Length; i++)
			{
				EventDelegate eventDelegate = new EventDelegate(this, "OnRoleBtnClick");
				eventDelegate.parameters[0] = new EventDelegate.Parameter(i);
				_roleBtns[i].onClick.Add(eventDelegate);
			}
		}

		public void SetContent(ArenaPlayerInfo arenaData)
		{
			adata = arenaData;
			nameLabel.text = arenaData.playername;
			forceLabel.text = arenaData.tbp.ToString();
			scoreLabel.text = $"{arenaData.score}P ({arenaData.rank + 1}th)";
			string text = CommonUtil.PName(arenaData.ptype, arenaData.pid);
			psnIDLabel.text = text;
			RoleData roleData = null;
			int num = 0;
			string empty = string.Empty;
			if (roleList == null)
			{
				roleList = new List<RoleData>();
			}
			else
			{
				roleList.Clear();
			}
			for (int i = 0; i < chaIconSprites.Length; i++)
			{
				empty = (i + 1).ToString();
				if (arenaData.teams.ContainsKey(empty))
				{
					roleData = arenaData.teams[empty];
					roleList.Add(roleData);
					chaIconSprites[i].enabled = true;
					AtlasUtil.LoadAtlas(roleData.Portrait110, chaIconSprites[num]);
					chaIconAvatarBack[i].enabled = true;
					CommonUtil.SetAvatarBonusBack(chaIconAvatarBack[i], roleData.AvatarBonusRank);
					num++;
				}
			}
			for (int j = num; j < chaIconSprites.Length; j++)
			{
				chaIconSprites[j].enabled = false;
				chaIconAvatarBack[j].enabled = false;
			}
			selfBGObj.SetGoActive(arenaData.rank == SingletonBase<PlayerArena>.Instance.IndividualGeneral.rank && arenaData.playername == SingletonBase<PlayerArena>.Instance.MyArenaTeam.playername);
			if (arenaData.rank < 3)
			{
				topBezel.SetGoActive(bActive: true);
			}
			else
			{
				topBezel.SetGoActive(bActive: false);
			}
		}

		private void OnRoleBtnClick(int btnIndex)
		{
			SingletonBase<PlayerArena>.Instance.PreviewPlayer(adata.uid, btnIndex);
		}
	}
}
