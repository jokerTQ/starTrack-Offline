using System;
using Game.Core.Extension;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UITrainingSelectionRole : MonoBehaviour
	{
		[SerializeField]
		private UISprite _spPotentialStar;

		[SerializeField]
		private UISprite _spAdd;

		[SerializeField]
		private UILabel _lbLv;

		[SerializeField]
		private UILabel _lbAttrBonus;

		[SerializeField]
		private UIPlayTween _ptPotentialStar;

		[SerializeField]
		private UIButton _btn;

		private bool _selectable;

		private Action<UITrainingSelectionRole> _onClickAction;

		private Action<UITrainingSelectionRole, bool> _onHoverAction;

		public RoleData Role { get; private set; }

		private void Start()
		{
			_btn.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonOnClick;
			_btn.gameObject.GetOrAddComponent<UIEventListener>().onHover = ButtonOnHover;
		}

		private void ButtonOnClick(GameObject go)
		{
			if (_onClickAction != null)
			{
				_onClickAction(this);
			}
		}

		private void ButtonOnHover(GameObject go, bool hoverState)
		{
			if (_onHoverAction != null)
			{
				_onHoverAction(this, hoverState);
			}
		}

		public void SetOnClickAction(Action<UITrainingSelectionRole> action)
		{
			_onClickAction = action;
		}

		public void SetOnHoverAction(Action<UITrainingSelectionRole, bool> action)
		{
			_onHoverAction = action;
		}

		public bool SetRole(RoleData role)
		{
			if (!_selectable)
			{
				return false;
			}
			Role = role;
			UpdateInfo();
			return true;
		}

		public void SetSelectable(bool selectable)
		{
			_selectable = selectable;
			_btn.enabled = selectable;
			_spAdd.gameObject.SetGoActive(selectable);
		}

		public void RemoveRole()
		{
			Role = null;
			UpdateInfo();
		}

		private void UpdateInfo()
		{
			SetCharPortrait();
			SetLevelLabel();
			SetAttrBonusLabel();
		}

		private void SetCharPortrait()
		{
			if (Role == null)
			{
				_spPotentialStar.gameObject.SetGoActive(bActive: false);
				return;
			}
			_spPotentialStar.gameObject.SetGoActive(bActive: true);
			_ptPotentialStar.Play(forward: true);
			AtlasUtil.LoadAtlas(Role.Portrait110, _spPotentialStar);
		}

		private void SetLevelLabel()
		{
			if (Role != null && !(_lbLv == null))
			{
				_lbLv.text = $"LV{Role.level}";
			}
		}

		private void SetAttrBonusLabel()
		{
			if (Role != null && !(_lbAttrBonus == null))
			{
				_lbAttrBonus.text = Role.GetAttrBonusText();
			}
		}
	}
}
