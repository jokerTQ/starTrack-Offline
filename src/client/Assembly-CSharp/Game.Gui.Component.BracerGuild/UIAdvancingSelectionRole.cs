using System;
using Game.Core.Extension;
using Game.Gui.Component.Role;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIAdvancingSelectionRole : MonoBehaviour
	{
		private const int ADVANCING_NORMAL_NEED = 1000087;

		private const int ADVANCING_SPECIAL_NEED = 1000085;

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

		private UIAdvancing _uiAdvancing;

		private Action<UIAdvancingSelectionRole> _onClickAction;

		private Action<UIAdvancingSelectionRole, bool> _onHoverAction;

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

		public void Init(UIAdvancing uiAdvancing)
		{
			_uiAdvancing = uiAdvancing;
		}

		public void SetOnClickAction(Action<UIAdvancingSelectionRole> action)
		{
			_onClickAction = action;
		}

		public void SetOnHoverAction(Action<UIAdvancingSelectionRole, bool> action)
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
			base.gameObject.SetGoActive(selectable);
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
				if (_uiAdvancing != null)
				{
					_spPotentialStar.gameObject.SetGoActive(bActive: true);
					if (_uiAdvancing.GetUIAdvancingType() == UIAdvancingType.Normal)
					{
						AtlasUtil.LoadAtlas(1000087, _spPotentialStar);
					}
					else
					{
						AtlasUtil.LoadAtlas(1000085, _spPotentialStar);
					}
					_spPotentialStar.alpha = 0.5f;
				}
			}
			else
			{
				_spPotentialStar.gameObject.SetGoActive(bActive: true);
				_ptPotentialStar.Play(forward: true);
				AtlasUtil.LoadAtlas(Role.Portrait110, _spPotentialStar);
			}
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
