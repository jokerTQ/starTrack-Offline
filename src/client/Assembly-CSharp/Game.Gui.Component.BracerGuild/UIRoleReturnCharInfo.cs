using System;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIRoleReturnCharInfo : MonoBehaviour
	{
		[SerializeField]
		private GameObject _selectObj;

		[SerializeField]
		private GameObject _unselectObj;

		[SerializeField]
		private UIPlayTween _playSelectObj;

		[SerializeField]
		private UIPlayTween _playUnselectObj;

		[SerializeField]
		private UISprite _spPortrait;

		[SerializeField]
		private UISprite _spElement;

		[SerializeField]
		private GameObject _goLock;

		[SerializeField]
		private UILabel _lbCharName;

		[SerializeField]
		private UILabel _lbCombatScore;

		[SerializeField]
		private UILabel _lbLvNumber;

		[SerializeField]
		private UILabel _lbStrNumber;

		[SerializeField]
		private UILabel _lbDefNumber;

		[SerializeField]
		private UILabel _lbAtsNumber;

		[SerializeField]
		private UILabel _lbAdfNumber;

		[SerializeField]
		private UILabel _lbDexNumber;

		[SerializeField]
		private UILabel _lbAglNumber;

		[SerializeField]
		private UILabel _lbSpdNumber;

		[SerializeField]
		private UILabel _lbRngNumber;

		[SerializeField]
		private UILabel _lbLuck;

		[SerializeField]
		private RarityComponent _rarity;

		[SerializeField]
		private UILabel _lbAttrBonus;

		[SerializeField]
		private UILabel _lbCombatScoreDiff;

		[SerializeField]
		private UILabel _lbLvNumberDiff;

		[SerializeField]
		private UILabel _lbStrNumberDiff;

		[SerializeField]
		private UILabel _lbDefNumberDiff;

		[SerializeField]
		private UILabel _lbAtsNumberDiff;

		[SerializeField]
		private UILabel _lbAdfNumberDiff;

		[SerializeField]
		private UILabel _lbDexNumberDiff;

		[SerializeField]
		private UILabel _lbAglNumberDiff;

		[SerializeField]
		private UILabel _lbSpdNumberDiff;

		[SerializeField]
		private UILabel _lbRngNumberDiff;

		[SerializeField]
		private UILabel _lbLuckDiff;

		[SerializeField]
		private RarityComponent _rarityDiff;

		[SerializeField]
		private UISprite _spRarityArrow;

		[SerializeField]
		private TweenAlpha _onSelect;

		[SerializeField]
		private TweenColor _onRoleColor;

		[SerializeField]
		private RarityComponent _needRarity;

		[SerializeField]
		private GameObject _goRequireRarity;

		[SerializeField]
		private GameObject _bgLegend;

		[SerializeField]
		private GameObject _bannerLegend;

		private RoleReturnResult _result;

		private bool _isNormal;

		private Action _roleOnClickAction;

		public RoleData Role { get; private set; }

		public void RoleOnClick()
		{
			if (_roleOnClickAction != null)
			{
				_roleOnClickAction();
			}
		}

		public void SetRoleOnClickAction(Action action)
		{
			_roleOnClickAction = action;
		}

		public void Reset()
		{
			SetRole(null);
			SetUISelecting(selecting: false);
		}

		public void SetRole(RoleData role)
		{
			Role = role;
			UpdateRolePicture();
			UpdateValue();
			UpdateReturnable();
			ClearDiffValue();
		}

		public void SetUISelecting(bool selecting)
		{
			_onSelect.Play(selecting);
			_onRoleColor.Play(!selecting);
			_goRequireRarity.SetGoActive(selecting);
		}

		public void UpdateReturnRoleResult(RoleReturnResult result)
		{
			_result = result;
			UpdateDiffAttribute();
		}

		private void UpdateValue()
		{
			if (Role == null)
			{
				ClearValue();
				return;
			}
			_lbCharName.text = Role.Name;
			CommonUtil.SetElementSprite(_spElement, Role.Element);
			_lbCombatScore.text = $"{Role.GetRoleOriginScore()}";
			_lbLvNumber.text = $"{Role.level}";
			_lbLvNumber.color = Color.white;
			_lbStrNumber.text = $"{Role.Str}";
			_lbDefNumber.text = $"{Role.Def}";
			_lbAtsNumber.text = $"{Role.Ats}";
			_lbAdfNumber.text = $"{Role.Adf}";
			_lbSpdNumber.text = $"{Role.Spd}";
			_lbDexNumber.text = $"{Role.Dex}";
			_lbAglNumber.text = $"{Role.Agl}";
			_lbRngNumber.text = $"{Role.Rng}";
			_lbLuck.text = $"{Role.luck}";
			_lbAttrBonus.text = Role.GetAttrBonusText();
			_rarity.gameObject.SetGoActive(bActive: true);
			_rarity.SetRarity(Role);
		}

		private void UpdateDiffAttribute()
		{
			if (Role == null)
			{
				ClearDiffValue();
				return;
			}
			if (_result == null || _result.role == null)
			{
				ClearDiffValue();
				return;
			}
			int level = _result.role.level;
			int id = _result.role.id;
			RoleData roleData = SingletonBase<PlayerRole>.Instance.CreateDummyRole(id, level);
			CompareDiffAbility(_lbCombatScoreDiff, Role.GetRoleScore(), roleData.GetRoleScore());
			CompareDiffAbility(_lbStrNumberDiff, Role.Str, roleData.Str);
			CompareDiffAbility(_lbDefNumberDiff, Role.Def, roleData.Def);
			CompareDiffAbility(_lbAtsNumberDiff, Role.Ats, roleData.Ats);
			CompareDiffAbility(_lbAdfNumberDiff, Role.Adf, roleData.Adf);
			CompareDiffAbility(_lbSpdNumberDiff, Role.Spd, roleData.Spd);
			CompareDiffAbility(_lbDexNumberDiff, Role.Dex, roleData.Dex);
			CompareDiffAbility(_lbAglNumberDiff, Role.Agl, roleData.Agl);
			CompareDiffAbility(_lbRngNumberDiff, Role.Rng, roleData.Rng);
			CompareDiffAbility(_lbLvNumberDiff, Role.level, roleData.level);
			_lbLvNumberDiff.color = Color.white;
			_rarityDiff.gameObject.SetGoActive(bActive: true);
			_rarityDiff.SetRarity(roleData);
			_spRarityArrow.gameObject.SetGoActive(bActive: true);
		}

		private void UpdateRolePicture()
		{
			if (Role != null)
			{
				_selectObj.SetGoActive(bActive: true);
				_unselectObj.SetGoActive(bActive: false);
				AtlasUtil.LoadAtlas(Role.CharAvgHalf, _spPortrait, LoadAtlasOptions.None, SpriteNotifyFinish);
				_goLock.SetGoActive(Role.locked);
				_playSelectObj.Play(forward: true);
				if (Role.Rank == RoleRank.LE)
				{
					_bgLegend.SetGoActive(bActive: true);
					_bannerLegend.SetGoActive(bActive: true);
				}
				else
				{
					_bgLegend.SetGoActive(bActive: false);
					_bannerLegend.SetGoActive(bActive: false);
				}
			}
			else
			{
				_selectObj.SetGoActive(bActive: false);
				_unselectObj.SetGoActive(bActive: true);
				_playUnselectObj.Play(forward: true);
			}
		}

		private void SpriteNotifyFinish(UISprite uiSprite)
		{
			uiSprite.MakePixelPerfect();
		}

		private void CompareDiffAbility(UILabel roleLabel, int oldValue, int newValue)
		{
			if (oldValue != newValue)
			{
				roleLabel.gameObject.SetGoActive(bActive: true);
				roleLabel.text = $"{newValue}";
			}
			else
			{
				roleLabel.gameObject.SetGoActive(bActive: false);
			}
		}

		private void ClearValue()
		{
			_spElement.spriteName = string.Empty;
			_lbCombatScore.text = "---";
			_lbLvNumber.text = "---";
			_lbLvNumber.color = Color.white;
			_lbStrNumber.text = "---";
			_lbDefNumber.text = "---";
			_lbAtsNumber.text = "---";
			_lbAdfNumber.text = "---";
			_lbDexNumber.text = "---";
			_lbAglNumber.text = "---";
			_lbSpdNumber.text = "---";
			_lbRngNumber.text = "---";
			_rarity.gameObject.SetGoActive(bActive: false);
		}

		private void ClearDiffValue()
		{
			_lbCombatScoreDiff.gameObject.SetGoActive(bActive: false);
			_lbLvNumberDiff.gameObject.SetGoActive(bActive: false);
			_lbStrNumberDiff.gameObject.SetGoActive(bActive: false);
			_lbDefNumberDiff.gameObject.SetGoActive(bActive: false);
			_lbAtsNumberDiff.gameObject.SetGoActive(bActive: false);
			_lbAdfNumberDiff.gameObject.SetGoActive(bActive: false);
			_lbDexNumberDiff.gameObject.SetGoActive(bActive: false);
			_lbAglNumberDiff.gameObject.SetGoActive(bActive: false);
			_lbSpdNumberDiff.gameObject.SetGoActive(bActive: false);
			_lbRngNumberDiff.gameObject.SetGoActive(bActive: false);
			_lbLuckDiff.gameObject.SetGoActive(bActive: false);
			_rarityDiff.gameObject.SetGoActive(bActive: false);
			_spRarityArrow.gameObject.SetGoActive(bActive: false);
		}

		private void UpdateReturnable()
		{
			_needRarity.SetRarity(5, 5);
		}
	}
}
