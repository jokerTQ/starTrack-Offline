using System;
using Game.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Role;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIRoleListUnit : UIPageViewItemBase<RoleData>
	{
		public static class BusyMsgID
		{
			public const int WORKING = 1050;

			public const int ANABASIS = 1051;

			public const int COMPILING = 1052;

			public const int VIP_CHAR = 1053;

			public const int MENTEE = 1056;

			public const int MENTOR = 1075;

			public const int LOCKING = 1060;
		}

		[SerializeField]
		private UISprite _spChar;

		[SerializeField]
		private UILabel _lbLevel;

		[SerializeField]
		private UILabel _lbCombatStr;

		[SerializeField]
		private UISprite _spRarity;

		[SerializeField]
		private UISprite _spMask;

		[SerializeField]
		private UISprite _spCheck;

		[SerializeField]
		private UILabel _lbBusy;

		[SerializeField]
		private UISprite _spLock;

		[SerializeField]
		private UISprite _spState;

		[SerializeField]
		private UISprite _spElement;

		[SerializeField]
		private RarityComponent _rarityComponent;

		public bool returnDarkRole;

		public bool showEmptyRole;

		private bool _busy;

		private UIRoleList.QueueMethod _queueMethod;

		public RoleData Role { get; private set; }

		public UIRoleList.BlackMethod BlackMode { get; private set; }

		public Action<UIRoleListUnit> DoClick { get; set; }

		public Action<UIRoleListUnit, bool> DoHover { get; set; }

		public UIRoleList TrainingCharList { get; set; }

		private void Awake()
		{
			returnDarkRole = false;
			BlackMode = UIRoleList.BlackMethod.Not;
		}

		public override void OnSetData()
		{
			SetRole(Data);
		}

		public override void OnCancelData()
		{
			SetRole(null);
		}

		public void OnHover(bool hoverState)
		{
			if (DoHover != null)
			{
				DoHover(this, hoverState);
			}
		}

		public void ClickRole()
		{
			if (DoClick != null && (!_busy || returnDarkRole))
			{
				DoClick(this);
			}
		}

		public void SetRole(RoleData role)
		{
			Role = role;
			UpdateAttribute();
		}

		public void SetMode(UIRoleList.QueueMethod method)
		{
			_queueMethod = method;
			switch (method)
			{
			case UIRoleList.QueueMethod.Not:
				_lbLevel.gameObject.SetGoActive(bActive: false);
				_lbCombatStr.gameObject.SetGoActive(bActive: false);
				_spRarity.gameObject.SetGoActive(bActive: false);
				break;
			case UIRoleList.QueueMethod.Level:
				_lbLevel.gameObject.SetGoActive(bActive: true);
				_lbCombatStr.gameObject.SetGoActive(bActive: false);
				_spRarity.gameObject.SetGoActive(bActive: false);
				break;
			case UIRoleList.QueueMethod.Acquire:
				_lbLevel.gameObject.SetGoActive(bActive: false);
				_lbCombatStr.gameObject.SetGoActive(bActive: true);
				_spRarity.gameObject.SetGoActive(bActive: false);
				break;
			case UIRoleList.QueueMethod.Rarity:
				_lbLevel.gameObject.SetGoActive(bActive: false);
				_lbCombatStr.gameObject.SetGoActive(bActive: false);
				_spRarity.gameObject.SetGoActive(bActive: true);
				break;
			case UIRoleList.QueueMethod.AddTime:
				_lbLevel.gameObject.SetGoActive(bActive: true);
				_lbCombatStr.gameObject.SetGoActive(bActive: false);
				_spRarity.gameObject.SetGoActive(bActive: false);
				break;
			default:
				Log.Warn("Unknown queue mothod {0}", method);
				break;
			}
		}

		public void SetRoleStatusDisplay(UIRoleList.BlackMethod method)
		{
			switch (method)
			{
			case UIRoleList.BlackMethod.Not:
				_spMask.gameObject.SetGoActive(bActive: false);
				BlackMode = UIRoleList.BlackMethod.Not;
				_busy = false;
				break;
			case UIRoleList.BlackMethod.Main:
				_spMask.gameObject.SetGoActive(bActive: true);
				_spCheck.gameObject.SetGoActive(bActive: false);
				_lbBusy.gameObject.SetGoActive(bActive: true);
				_lbBusy.text = RTDesignUtil.TextForm.GetText(1053);
				BlackMode = UIRoleList.BlackMethod.Main;
				_busy = true;
				break;
			case UIRoleList.BlackMethod.SelectTraining:
				_spMask.gameObject.SetGoActive(bActive: true);
				_spCheck.gameObject.SetGoActive(bActive: false);
				_lbBusy.gameObject.SetGoActive(bActive: true);
				_lbBusy.text = RTDesignUtil.TextForm.GetText(1056);
				BlackMode = UIRoleList.BlackMethod.SelectTraining;
				_busy = true;
				break;
			case UIRoleList.BlackMethod.SelectChar:
				_spMask.gameObject.SetGoActive(bActive: true);
				_spCheck.gameObject.SetGoActive(bActive: true);
				_lbBusy.gameObject.SetGoActive(bActive: false);
				BlackMode = UIRoleList.BlackMethod.SelectChar;
				_busy = true;
				break;
			case UIRoleList.BlackMethod.Work:
				_spMask.gameObject.SetGoActive(bActive: true);
				_spCheck.gameObject.SetGoActive(bActive: false);
				_lbBusy.gameObject.SetGoActive(bActive: true);
				_lbBusy.text = RTDesignUtil.TextForm.GetText(1050);
				BlackMode = UIRoleList.BlackMethod.Work;
				_busy = true;
				break;
			case UIRoleList.BlackMethod.Anabasis:
				_spMask.gameObject.SetGoActive(bActive: true);
				_spCheck.gameObject.SetGoActive(bActive: false);
				_lbBusy.gameObject.SetGoActive(bActive: true);
				_lbBusy.text = RTDesignUtil.TextForm.GetText(1051);
				BlackMode = UIRoleList.BlackMethod.Anabasis;
				_busy = true;
				break;
			case UIRoleList.BlackMethod.Compiled:
				_spMask.gameObject.SetGoActive(bActive: true);
				_spCheck.gameObject.SetGoActive(bActive: false);
				_lbBusy.gameObject.SetGoActive(bActive: true);
				_lbBusy.text = RTDesignUtil.TextForm.GetText(1052);
				BlackMode = UIRoleList.BlackMethod.Compiled;
				_busy = true;
				break;
			case UIRoleList.BlackMethod.MenteeBusy:
				_spMask.gameObject.SetGoActive(bActive: true);
				_spCheck.gameObject.SetGoActive(bActive: true);
				_lbBusy.gameObject.SetGoActive(bActive: true);
				_lbBusy.text = RTDesignUtil.TextForm.GetText(1056);
				_busy = true;
				break;
			case UIRoleList.BlackMethod.MentorBusy:
				_spMask.gameObject.SetGoActive(bActive: true);
				_spCheck.gameObject.SetGoActive(bActive: true);
				_lbBusy.gameObject.SetGoActive(bActive: true);
				_lbBusy.text = RTDesignUtil.TextForm.GetText(1075);
				_busy = true;
				break;
			case UIRoleList.BlackMethod.MenteeSelectable:
				_spMask.gameObject.SetGoActive(bActive: true);
				_spCheck.gameObject.SetGoActive(bActive: true);
				_lbBusy.gameObject.SetGoActive(bActive: true);
				_lbBusy.text = RTDesignUtil.TextForm.GetText(1056);
				_busy = false;
				break;
			case UIRoleList.BlackMethod.MentorSelectable:
				_spMask.gameObject.SetGoActive(bActive: true);
				_spCheck.gameObject.SetGoActive(bActive: true);
				_lbBusy.gameObject.SetGoActive(bActive: true);
				_lbBusy.text = RTDesignUtil.TextForm.GetText(1075);
				_busy = false;
				break;
			case UIRoleList.BlackMethod.Locked:
				_spMask.gameObject.SetGoActive(bActive: true);
				_spCheck.gameObject.SetGoActive(bActive: false);
				_lbBusy.gameObject.SetGoActive(bActive: true);
				_lbBusy.text = RTDesignUtil.TextForm.GetText(1060);
				BlackMode = UIRoleList.BlackMethod.Locked;
				_busy = true;
				break;
			case UIRoleList.BlackMethod.AdvanceRarity:
				_spMask.gameObject.SetGoActive(bActive: true);
				_spCheck.gameObject.SetGoActive(bActive: false);
				_lbBusy.gameObject.SetGoActive(bActive: true);
				_lbBusy.text = string.Empty;
				BlackMode = UIRoleList.BlackMethod.AdvanceRarity;
				_busy = true;
				break;
			case UIRoleList.BlackMethod.Unselectable:
				_spMask.gameObject.SetGoActive(bActive: true);
				_spCheck.gameObject.SetGoActive(bActive: false);
				_lbBusy.gameObject.SetGoActive(bActive: false);
				BlackMode = UIRoleList.BlackMethod.Unselectable;
				_busy = true;
				break;
			case UIRoleList.BlackMethod.Unconsumable:
				_spMask.gameObject.SetGoActive(bActive: true);
				_spCheck.gameObject.SetGoActive(bActive: false);
				_lbBusy.gameObject.SetGoActive(bActive: false);
				BlackMode = UIRoleList.BlackMethod.Unconsumable;
				_busy = false;
				break;
			default:
				Log.Warn("Unknown black method {0}", method);
				break;
			}
		}

		private void UpdateAttribute()
		{
			if (Role == null)
			{
				if (showEmptyRole)
				{
					HideRoleObjects();
				}
				else
				{
					base.gameObject.SetGoActive(bActive: false);
				}
				return;
			}
			base.gameObject.SetGoActive(bActive: true);
			SetLevelLabel();
			SetCombatLabel();
			SetPortraitSprite();
			SetRaritySprite();
			SetRarityCompenent();
			SetLockIcon();
			SetBehaviourIcon();
			SetElementIcon();
			SetMode(_queueMethod);
		}

		private void HideRoleObjects()
		{
			_lbLevel.gameObject.SetGoActive(bActive: false);
			_lbCombatStr.gameObject.SetGoActive(bActive: false);
			_spChar.gameObject.SetGoActive(bActive: false);
			_spRarity.gameObject.SetGoActive(bActive: false);
			_rarityComponent.gameObject.SetGoActive(bActive: false);
			_spLock.gameObject.SetGoActive(bActive: false);
			_spState.gameObject.SetGoActive(bActive: false);
			_spElement.gameObject.SetGoActive(bActive: false);
			_lbBusy.gameObject.SetGoActive(bActive: false);
			_spMask.gameObject.SetGoActive(bActive: false);
		}

		private void SetLevelLabel()
		{
			_lbLevel.gameObject.SetGoActive(bActive: true);
			_lbLevel.text = Role.level.ToString();
		}

		private void SetCombatLabel()
		{
			_lbCombatStr.gameObject.SetGoActive(bActive: true);
			_lbCombatStr.text = Role.GetRoleScore().ToString();
		}

		private void SetPortraitSprite()
		{
			_spChar.gameObject.SetGoActive(bActive: true);
			AtlasUtil.LoadAtlas(Role.Portrait110, _spChar);
		}

		private void SetRaritySprite()
		{
			_spRarity.gameObject.SetGoActive(bActive: true);
			_spRarity.spriteName = GetRaritySpriteName(Role.Rarity);
		}

		private void SetRarityCompenent()
		{
			_rarityComponent.gameObject.SetGoActive(bActive: true);
			_rarityComponent.SetRarity(Role);
		}

		private void SetLockIcon()
		{
			_spLock.gameObject.SetGoActive(Role.locked);
		}

		private void SetBehaviourIcon()
		{
			_spState.gameObject.SetGoActive(bActive: true);
			CommonUtil.SetRoleBehaviorSprite(_spState, Role.behavior);
		}

		private void SetElementIcon()
		{
			_spElement.gameObject.SetGoActive(bActive: true);
			int spriteRowID = (int)(310 + Role.Element);
			AtlasUtil.LoadAtlas(spriteRowID, _spElement);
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
	}
}
