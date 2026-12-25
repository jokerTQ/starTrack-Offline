using System;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.Level;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UITrainingCharInfo : MonoBehaviour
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
		private UIExpBar _expBar;

		[SerializeField]
		private TweenAlpha _onSelect;

		[SerializeField]
		private TweenColor _onRoleColor;

		[SerializeField]
		private RarityComponent _rarityComponent;

		[SerializeField]
		private GameObject _strUpgradeTip;

		[SerializeField]
		private GameObject _defUpgradeTip;

		[SerializeField]
		private GameObject _atsUpgradeTip;

		[SerializeField]
		private GameObject _adfUpgradeTip;

		[SerializeField]
		private GameObject _bgLegend;

		[SerializeField]
		private GameObject _bannerLegend;

		private RoleTrainingResult _result;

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
			UpdateAttrBonusTip();
		}

		public void SetRole(RoleData role)
		{
			Role = role;
			UpdateRolePicture();
			UpdateAttribute();
			UpdateDiffAttribute();
		}

		public void SetUISelecting(bool selecting)
		{
			_onSelect.Play(selecting);
			_onRoleColor.Play(!selecting);
		}

		public void UpdateTrainingResult(RoleTrainingResult result)
		{
			_result = result;
			UpdateExp();
			UpdateDiffAttribute();
			UpdateAttrBonusTip(_result.upgradePhysical, _result.upgradeMagic);
		}

		private void UpdateAttribute()
		{
			if (Role == null)
			{
				ClearAttribute();
				return;
			}
			_rarityComponent.SetRarity(Role);
			_lbCharName.text = Role.Name;
			CommonUtil.SetElementSprite(_spElement, Role.Element);
			_lbCombatScore.text = $"{Role.GetRoleOriginScore()}";
			_lbLvNumber.text = $"{Role.level}";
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
			Level level = SingletonBase<PlayerLevel>.Instance.GetLevel(Role.uid);
			_expBar.SetBaseLevel(level);
		}

		private void UpdateDiffAttribute()
		{
			if (Role == null || _result == null)
			{
				ClearDiffValue();
				return;
			}
			RoleData virtualRoleByLv = Role.GetVirtualRoleByLv(_result.lv);
			CompareDiffAbility(_lbCombatScore, _lbCombatScoreDiff, Role.GetRoleOriginScore(), virtualRoleByLv.GetRoleScore());
			CompareDiffAbility(_lbLvNumber, _lbLvNumberDiff, Role.level, virtualRoleByLv.level);
			CompareDiffAbility(_lbStrNumber, _lbStrNumberDiff, Role.Str, virtualRoleByLv.Str, _strUpgradeTip);
			CompareDiffAbility(_lbDefNumber, _lbDefNumberDiff, Role.Def, virtualRoleByLv.Def, _defUpgradeTip);
			CompareDiffAbility(_lbAtsNumber, _lbAtsNumberDiff, Role.Ats, virtualRoleByLv.Ats, _atsUpgradeTip);
			CompareDiffAbility(_lbAdfNumber, _lbAdfNumberDiff, Role.Adf, virtualRoleByLv.Adf, _adfUpgradeTip);
			CompareDiffAbility(_lbSpdNumber, _lbSpdNumberDiff, Role.Spd, virtualRoleByLv.Spd);
			CompareDiffAbility(_lbDexNumber, _lbDexNumberDiff, Role.Dex, virtualRoleByLv.Dex);
			CompareDiffAbility(_lbAglNumber, _lbAglNumberDiff, Role.Agl, virtualRoleByLv.Agl);
			CompareDiffAbility(_lbRngNumber, _lbRngNumberDiff, Role.Rng, virtualRoleByLv.Rng);
			if (Role.luck != _result.luck)
			{
				_lbLuckDiff.gameObject.SetGoActive(bActive: true);
				_lbLuckDiff.text = $"+{_result.luck - Role.luck}";
			}
			else
			{
				_lbLuckDiff.gameObject.SetGoActive(bActive: false);
			}
		}

		private void UpdateExp()
		{
			_expBar.SetIncreasedExp(_result.increasedXp);
		}

		private void UpdateAttrBonusTip(bool showPhysical = false, bool showMagic = false)
		{
			_strUpgradeTip.SetGoActive(showPhysical);
			_defUpgradeTip.SetGoActive(showPhysical);
			_atsUpgradeTip.SetGoActive(showMagic);
			_adfUpgradeTip.SetGoActive(showMagic);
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

		private void CompareDiffAbility(UILabel roleLabel, UILabel diffLabel, int oldValue, int newValue, GameObject tip = null)
		{
			if (oldValue != newValue)
			{
				diffLabel.gameObject.SetGoActive(bActive: true);
				diffLabel.text = $"{newValue}";
				if (tip != null)
				{
					tip.transform.parent = diffLabel.transform;
					tip.transform.localPosition = Vector3.zero;
				}
			}
			else
			{
				if (tip != null)
				{
					tip.transform.parent = roleLabel.transform;
					tip.transform.localPosition = Vector3.zero;
				}
				diffLabel.gameObject.SetGoActive(bActive: false);
			}
		}

		private void ClearAttribute()
		{
			ClearValue();
			ClearDiffValue();
			ClearExp();
		}

		private void ClearValue()
		{
			_spElement.spriteName = string.Empty;
			_lbCombatScore.text = "---";
			_lbLvNumber.text = "---";
			_lbStrNumber.text = "---";
			_lbDefNumber.text = "---";
			_lbAtsNumber.text = "---";
			_lbAdfNumber.text = "---";
			_lbDexNumber.text = "---";
			_lbAglNumber.text = "---";
			_lbSpdNumber.text = "---";
			_lbRngNumber.text = "---";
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
		}

		private void ClearExp()
		{
			_expBar.SetBaseLevel(null);
		}
	}
}
