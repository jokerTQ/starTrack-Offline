using System;
using Game.Common;
using Game.Gui.Component.Common;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIInheritCharInfo : MonoBehaviour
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
		private RarityComponent _rarity;

		[SerializeField]
		private UILabel _lbAttrBonus;

		[SerializeField]
		private TweenAlpha _onSelect;

		[SerializeField]
		private TweenColor _onRoleColor;

		private Action _roleOnClickAction;

		private RoleData _role;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void RoleOnClick()
		{
			if (_roleOnClickAction != null)
			{
				_roleOnClickAction();
			}
		}

		public void SetCharInfo(RoleData role)
		{
			_role = role;
			if (_role != null)
			{
				_selectObj.SetGoActive(bActive: true);
				_unselectObj.SetGoActive(bActive: false);
				AtlasUtil.LoadAtlas(_role.CharAvgHalf, _spPortrait, LoadAtlasOptions.None, SpriteNotifyFinish);
				CommonUtil.SetElementSprite(_spElement, _role.Element);
				_lbCharName.text = _role.Name;
				_rarity.gameObject.SetGoActive(bActive: true);
				_rarity.SetRarity(_role);
				_lbAttrBonus.text = _role.GetAttrBonusText();
				_goLock.SetGoActive(_role.locked);
				_playSelectObj.Play(forward: true);
			}
			else
			{
				_selectObj.SetGoActive(bActive: false);
				_unselectObj.SetGoActive(bActive: true);
				_spElement.spriteName = string.Empty;
				_lbCharName.text = string.Empty;
				_rarity.gameObject.SetGoActive(bActive: false);
				_lbAttrBonus.text = string.Empty;
				_goLock.SetGoActive(bActive: false);
				_playUnselectObj.Play(forward: true);
			}
			SetUISelecting(selecting: false);
		}

		private void SpriteNotifyFinish(UISprite uiSprite)
		{
			uiSprite.MakePixelPerfect();
		}

		public RoleData GetChar()
		{
			return _role;
		}

		public void ResetUI()
		{
			SetCharInfo(_role);
		}

		public void SetRoleOnClickAction(Action action)
		{
			_roleOnClickAction = action;
		}

		public void SetUISelecting(bool selecting)
		{
			_onRoleColor.Play(!selecting);
		}
	}
}
