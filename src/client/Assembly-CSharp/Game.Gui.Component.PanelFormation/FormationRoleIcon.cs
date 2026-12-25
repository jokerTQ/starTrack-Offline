using System;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.Role;
using Game.Gui.Panel;
using Game.Player.Arena;
using Game.Player.Role;
using Game.Res.Atlas;
using TitanUtil;

namespace Game.Gui.Component.PanelFormation
{
	[Serializable]
	public class FormationRoleIcon : FormationRoleBase
	{
		public UISprite spState;

		public UISprite spChar;

		public UISprite spElement;

		public UISprite spElementOrb;

		public UISprite spRarity;

		public UISprite spBgLv;

		public UISprite spBgCombatScore;

		public UISprite spBlack;

		public UISprite spSelected;

		public UISprite spLuck;

		public UISprite spPoint;

		public UISprite spAvatarBg;

		public UILabel lbLv;

		public UILabel lbScore;

		public UILabel lbLuck;

		public UILabel lbBusy;

		public UILabel lbAttrBonus;

		public RarityComponent rarity;

		public UIRoleAvatarBonusBack avatarBack;

		public DisplayType displayType;

		private SortType _previousSortType;

		public override void SetRole(RoleData role)
		{
			base.Role = role;
			if (role == null)
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			base.gameObject.SetGoActive(bActive: true);
			AtlasUtil.LoadAtlas(base.Role.Portrait110, spChar);
			CommonUtil.SetRoleBehaviorSprite(spState, base.Role.behavior);
			if ((bool)spElement)
			{
				CommonUtil.SetElementSprite(spElement, base.Role.Element);
			}
			CommonUtil.SetElementSprite(spElementOrb, base.Role.Element);
			if (rarity != null)
			{
				rarity.SetRarity(role);
			}
			if (spAvatarBg != null)
			{
				CommonUtil.SetAvatarBonusBack(spAvatarBg, base.Role.AvatarBonusRank);
			}
			spLocked.gameObject.SetGoActive(base.Role.locked);
			if (spPoint != null)
			{
				spPoint.gameObject.SetGoActive(SingletonBase<PlayerArena>.FInstanced.IsBanModeOn && SingletonBase<PlayerArena>.Instance.IsScorePlusRole(role.RoleGroup));
			}
			if (spBlack != null)
			{
				spBlack.gameObject.SetGoActive(SingletonBase<PlayerArena>.FInstanced.IsBanModeOn && SingletonBase<PlayerArena>.Instance.IsBannedRole(role.RoleGroup));
			}
			Reset();
			switch (sortType)
			{
			case SortType.Rarity:
				if (_previousSortType == SortType.Score)
				{
					SetScoreSpriteAndLabel(role);
				}
				else if (_previousSortType == SortType.Lv)
				{
					SetLevelSpriteAndLabel(role);
				}
				else if (_previousSortType == SortType.Luck)
				{
					SetLuckSpriteAndLabel(role);
				}
				break;
			case SortType.Score:
				SetScoreSpriteAndLabel(role);
				break;
			case SortType.Luck:
				SetLuckSpriteAndLabel(role);
				break;
			case SortType.AttrBonus:
				SetAttrBonusLabel(role);
				break;
			default:
				SetLevelSpriteAndLabel(role);
				break;
			}
			if (avatarBack != null)
			{
				avatarBack.SetRoleData(role);
			}
		}

		public void SetBusy(bool busy, int busyTextID = -1)
		{
			if (base.Role != null)
			{
				if (busy)
				{
					spBlack.gameObject.SetGoActive(bActive: true);
					lbBusy.text = RTDesignUtil.TextForm.GetText(busyTextID);
				}
				else
				{
					spBlack.gameObject.SetGoActive(bActive: false);
					lbBusy.text = string.Empty;
				}
			}
		}

		public void SetSelected(bool selected)
		{
			if (spSelected != null)
			{
				spSelected.gameObject.SetGoActive(selected);
			}
		}

		private void Reset()
		{
			lbScore.text = string.Empty;
			lbLv.text = string.Empty;
			spBgLv.gameObject.SetGoActive(bActive: false);
			spBgCombatScore.gameObject.SetGoActive(bActive: false);
			if (lbLuck != null)
			{
				lbLuck.gameObject.SetGoActive(bActive: false);
			}
		}

		private string GetRaritySpriteName(int rarity)
		{
			switch ((RoleRarity)rarity)
			{
			case RoleRarity.N:
				return "ui_common_icon_rarity_n";
			case RoleRarity.HN:
				return "ui_common_icon_rarity_hn";
			case RoleRarity.R:
				return "ui_common_icon_rarity_r";
			case RoleRarity.SR:
				return "ui_common_icon_rarity_sr";
			case RoleRarity.SSR:
				return "ui_common_icon_rarity_ssr";
			case RoleRarity.UR:
				return "ui_common_icon_rarity_ur";
			case RoleRarity.LE:
				return "ui_common_icon_rarity_le";
			default:
				Log.Warn("Get unknown rarity {0}", rarity);
				return string.Empty;
			}
		}

		private void SetLevelSpriteAndLabel(RoleData role)
		{
			spBgLv.gameObject.SetGoActive(bActive: true);
			lbLv.text = role.level.ToString();
			_previousSortType = SortType.Lv;
		}

		private void SetScoreSpriteAndLabel(RoleData role)
		{
			spBgCombatScore.gameObject.SetGoActive(bActive: true);
			lbScore.text = role.GetRoleScore().ToString();
			_previousSortType = SortType.Score;
		}

		private void SetLuckSpriteAndLabel(RoleData role)
		{
			if (spLuck != null)
			{
				spLuck.gameObject.SetGoActive(bActive: true);
			}
			if (lbLuck != null)
			{
				lbLuck.gameObject.SetGoActive(bActive: true);
				lbLuck.text = role.luck.ToString();
			}
			_previousSortType = SortType.Luck;
		}

		private void SetAttrBonusLabel(RoleData role)
		{
			lbAttrBonus.text = role.GetAttrBonusText();
			_previousSortType = SortType.Luck;
		}

		private void ShowCharInfo()
		{
			if (base.Role != null)
			{
				PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, delegate
				{
					PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
					panel.SetRole(base.Role, displayType);
				});
			}
		}

		private new void OnClick()
		{
			DisplayType displayType = this.displayType;
			if (displayType == DisplayType.Cabin)
			{
				base.OnClick();
			}
			else
			{
				ShowCharInfo();
			}
		}
	}
}
