using System;
using Game.Common;
using Game.Gui.Component.Common;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIAdvancingCharInfo : MonoBehaviour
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
		private GameObject _Chance;

		[SerializeField]
		private UILabel _lbChance;

		[SerializeField]
		private UILabel _lbNotAdvanceable;

		[SerializeField]
		private UILabel _lbMaxRarity;

		[SerializeField]
		private GameObject _goRequireLevel;

		[SerializeField]
		private UILabel _lbRequireLevel;

		[SerializeField]
		private UIGrid _gridPrompt;

		[SerializeField]
		private GameObject _goIsSpceialAdvancable;

		[SerializeField]
		private GameObject _goIsAvatarUpgradable;

		[SerializeField]
		private GameObject _goRequireRarity;

		[SerializeField]
		private GameObject _bgLegend;

		[SerializeField]
		private GameObject _bannerLegend;

		private RoleAdvancingResult _result;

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

		public void Reset(bool isNormal)
		{
			_isNormal = isNormal;
			SetRole(null);
			SetUISelecting(selecting: false);
		}

		public void SetRole(RoleData role)
		{
			Role = role;
			UpdateRolePicture();
			UpdateValue();
			UpdatePrompt();
			ClearAdvancable();
			ClearDiffValue();
			ClearChance();
		}

		public void SetUISelecting(bool selecting)
		{
			_onSelect.Play(selecting);
			_onRoleColor.Play(!selecting);
		}

		public void UpdateAdvancingResult(RoleAdvancingResult result, bool showChance)
		{
			_result = result;
			UpdateAdvancableLabel();
			UpdateMaxRarityLabel();
			UpdateRequireLevelLabel();
			UpdateChance(showChance);
			UpdateDiffAttribute();
		}

		private void UpdatePrompt()
		{
			if ((bool)_goIsSpceialAdvancable)
			{
				_goIsSpceialAdvancable.SetGoActive(!_isNormal && Role != null && Role.LevelMax != 40);
			}
			if ((bool)_goIsAvatarUpgradable)
			{
				_goIsAvatarUpgradable.SetGoActive(!_isNormal && Role != null && Role.AvatarId != 0);
			}
			if ((bool)_goRequireRarity)
			{
				_goRequireRarity.SetGoActive(!_isNormal && Role != null && Role.Rarity < 6);
			}
			_gridPrompt.Reposition();
		}

		private void UpdateAdvancableLabel()
		{
			_lbNotAdvanceable.gameObject.SetGoActive(bActive: false);
		}

		private void UpdateMaxRarityLabel()
		{
			_lbMaxRarity.gameObject.SetGoActive(bActive: false);
			if (_result == null && _isNormal)
			{
				_lbMaxRarity.gameObject.SetGoActive(bActive: true);
			}
		}

		private void UpdateRequireLevelLabel()
		{
			_goRequireLevel.SetGoActive(bActive: false);
			if (_result != null && !_result.lvMax && _result.role.level != _result.role.LevelMax)
			{
				_goRequireLevel.SetGoActive(bActive: true);
				_lbRequireLevel.text = $"{Role.LevelMax}";
				_lbLvNumber.color = Color.red;
			}
		}

		public void UpdateChance(bool showChance)
		{
			_lbChance.text = ((_result == null || _result.role == null) ? "0%" : $"{_result.chance}%");
			_Chance.SetGoActive(_result != null && showChance);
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
			if (_isNormal)
			{
				_lbLvNumber.text = $"{Role.level}";
			}
			else
			{
				_lbLvNumber.text = $"{Role.level}/{Role.LevelMax}";
			}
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
			RoleData virtualRoleByLv = Role.GetVirtualRoleByLv(level, id);
			CompareDiffAbility(_lbCombatScoreDiff, Role.GetRoleScore(), virtualRoleByLv.GetRoleScore());
			CompareDiffAbility(_lbStrNumberDiff, Role.Str, virtualRoleByLv.Str);
			CompareDiffAbility(_lbDefNumberDiff, Role.Def, virtualRoleByLv.Def);
			CompareDiffAbility(_lbAtsNumberDiff, Role.Ats, virtualRoleByLv.Ats);
			CompareDiffAbility(_lbAdfNumberDiff, Role.Adf, virtualRoleByLv.Adf);
			CompareDiffAbility(_lbSpdNumberDiff, Role.Spd, virtualRoleByLv.Spd);
			CompareDiffAbility(_lbDexNumberDiff, Role.Dex, virtualRoleByLv.Dex);
			CompareDiffAbility(_lbAglNumberDiff, Role.Agl, virtualRoleByLv.Agl);
			CompareDiffAbility(_lbRngNumberDiff, Role.Rng, virtualRoleByLv.Rng);
			if (_isNormal)
			{
				CompareDiffAbility(_lbLvNumberDiff, Role.level, virtualRoleByLv.level);
			}
			else
			{
				_lbLvNumberDiff.gameObject.SetGoActive(bActive: true);
				_lbLvNumberDiff.text = $"{virtualRoleByLv.level}/{virtualRoleByLv.LevelMax}";
			}
			_lbLvNumberDiff.color = Color.white;
			if (Role.luck != _result.luck)
			{
				_lbLuckDiff.gameObject.SetGoActive(bActive: true);
				_lbLuckDiff.text = $"+{_result.luck - Role.luck}";
			}
			else
			{
				_lbLuckDiff.gameObject.SetGoActive(bActive: false);
			}
			if (virtualRoleByLv.InitialRarity > Role.InitialRarity || virtualRoleByLv.Rarity > Role.Rarity)
			{
				_rarityDiff.gameObject.SetGoActive(bActive: true);
				_rarityDiff.SetRarity(virtualRoleByLv);
				_spRarityArrow.gameObject.SetGoActive(bActive: true);
			}
			else
			{
				_rarityDiff.gameObject.SetGoActive(bActive: false);
				_spRarityArrow.gameObject.SetGoActive(bActive: false);
			}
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

		private void ClearAdvancable()
		{
			_lbNotAdvanceable.gameObject.SetGoActive(bActive: false);
			_lbMaxRarity.gameObject.SetGoActive(bActive: false);
			_goRequireLevel.SetGoActive(bActive: false);
		}

		private void ClearChance()
		{
			_lbChance.text = "---";
		}
	}
}
