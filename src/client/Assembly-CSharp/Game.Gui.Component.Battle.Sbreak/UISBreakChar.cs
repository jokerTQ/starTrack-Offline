using System;
using Game.Battle.Role;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Gui.Component.Battle.Sbreak
{
	public class UISBreakChar : UIClickBase
	{
		[SerializeField]
		private UISbreakSprite _sbreakSprite;

		[SerializeField]
		private Color _disable;

		[SerializeField]
		private UISprite _arrow;

		[SerializeField]
		private UILabel _skillName;

		[SerializeField]
		private TweenScale _tween;

		private UIButton _button;

		private static readonly Color _skillNameActiveColor = new Color(1f, 1f, 1f, 1f);

		private static readonly Color _spriteActiveColor = new Color(0.5f, 0.5f, 0.5f, 1f);

		private bool NonSbreakTarget { get; set; }

		public Action<UISBreakChar> OnClickCB { get; set; }

		private UIButton Button
		{
			get
			{
				if (!_button)
				{
					_button = GetComponent<UIButton>();
				}
				return _button;
			}
		}

		public BattleUnit Unit { get; private set; }

		public bool IsSBreak => Unit != null && Unit.IsSBreak;

		public bool IsEnabled => Button.isEnabled;

		public void Reset()
		{
			Unit = null;
			OnClickCB = null;
		}

		public void SetUnit(BattleUnit unit)
		{
			if (Unit != null)
			{
				Unit.CharUI.ResetSBreak();
			}
			Unit = unit;
			if (unit.Property.DefaultScraft != null)
			{
				_skillName.text = unit.Property.DefaultScraft.Name;
			}
			else
			{
				_skillName.text = RTDesignUtil.TextForm.GetText(7204);
			}
			_sbreakSprite.Texture = unit.CharUI.SBreak;
			_sbreakSprite.Texture.SetGoActive(bActive: false);
		}

		public void UpdateEnable(bool nonSbreakTarget)
		{
			NonSbreakTarget = nonSbreakTarget;
			CheckEnable();
			if (Button.isEnabled)
			{
				_skillName.color = _skillNameActiveColor;
				_sbreakSprite.SetTintColor(_spriteActiveColor);
				return;
			}
			_skillName.color = Color.gray;
			_sbreakSprite.SetTintColor(_disable);
			if (_arrow.gameObject.activeSelf)
			{
				_arrow.gameObject.SetGoActive(bActive: false);
			}
		}

		public void OnTweenScaleEnd()
		{
			_tween.ResetToBeginning();
			if (OnClickCB != null)
			{
				OnClickCB(this);
			}
		}

		public void Show()
		{
			if ((bool)_sbreakSprite.Texture && !_sbreakSprite.Texture.activeInHierarchy)
			{
				_sbreakSprite.Texture.SetGoActive(bActive: true);
			}
		}

		protected override void Awake()
		{
			base.Awake();
			_arrow.gameObject.SetGoActive(bActive: false);
		}

		protected override void OnDestroy()
		{
			_button = null;
			OnClickCB = null;
			base.OnDestroy();
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			if ((bool)_tween)
			{
				_tween.Play(forward: true);
			}
		}

		private void CheckEnable()
		{
			if (Unit == null || Unit.Property == null || Unit.Property.DefaultScraft == null || IsIllegalSbreak() || Unit.IsDeath || Unit.IsSBreak || Unit.LockSBreak)
			{
				Button.isEnabled = false;
				return;
			}
			bool isEnabled = true;
			if (Unit.Property.Cp < 100f)
			{
				isEnabled = false;
			}
			if (SingletonBase<PlayerBattle>.Instance.IsUnlimited)
			{
				isEnabled = true;
			}
			Button.isEnabled = isEnabled;
		}

		private bool IsIllegalSbreak()
		{
			return NonSbreakTarget && Unit.Property.DefaultScraft.TargetInfo.CastEnemy;
		}

		private void OnHover(bool isOver)
		{
			_arrow.gameObject.SetGoActive(isOver);
		}
	}
}
