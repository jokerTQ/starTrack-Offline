using System.Collections.Generic;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Gui.Component.BracerGuild.EquipmentUpgrade;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelEquipmentUpgrade : PanelBase
	{
		[SerializeField]
		private UIEquipmentUpgrade _uiEquipmentUpgrade;

		private Dictionary<int, UIPlayTween> _uiTweens;

		private readonly int ICON_ENTER = 11;

		private readonly int ICON_EXIT = 19;

		private readonly int UPGRADE_COMPLETE = 101;

		private EventDispatcher<PanelEquipmentUpgradeEvent> _event;

		public EventDispatcher<PanelEquipmentUpgradeEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelEquipmentUpgradeEvent>();
				}
				return _event;
			}
		}

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		protected override void OnPanelAwake()
		{
			InitUiTweens();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			Reset();
			BR.GPanelMgr.PushReturnEvent(Back, this);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			if (customParameters != null && customParameters.Length != 0 && customParameters[0] is RoleData)
			{
				_uiEquipmentUpgrade.showRoleData = (RoleData)customParameters[0];
			}
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
		}

		protected override void OnPanelDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			_uiTweens.Clear();
			_uiTweens = null;
		}

		private void Reset()
		{
			PlayIcon(ICON_ENTER);
		}

		private void Back()
		{
			_uiEquipmentUpgrade.TempItem = null;
			DoDisableCommBackground();
			BR.GCorePanelMgr.ClosePanel("panel_eqptupgrade");
		}

		private void InitUiTweens()
		{
			if (_uiTweens != null)
			{
				return;
			}
			_uiTweens = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (!_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					if (uIPlayTween.tweenGroup == UPGRADE_COMPLETE)
					{
						uIPlayTween.resetOnPlay = true;
					}
					_uiTweens[uIPlayTween.tweenGroup] = uIPlayTween;
				}
			}
		}

		private void PlayIcon(int tweenGroup)
		{
			if (_uiTweens.ContainsKey(tweenGroup))
			{
				UIPlayTween uIPlayTween = _uiTweens[tweenGroup];
				if (uIPlayTween != null)
				{
					uIPlayTween.Play(forward: true);
				}
			}
		}

		public void PlayUpgradeEffect(bool forward)
		{
			if (_uiTweens.ContainsKey(UPGRADE_COMPLETE))
			{
				_uiTweens[UPGRADE_COMPLETE].Play(forward);
			}
		}
	}
}
