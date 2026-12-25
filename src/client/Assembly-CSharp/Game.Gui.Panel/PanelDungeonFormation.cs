using System;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelDungeonFormation : PanelBase
	{
		[SerializeField]
		private UIButton _btnCancel;

		[SerializeField]
		private EditDeployment _editDeployment;

		[SerializeField]
		private UIPlayTween _ptEnter;

		[SerializeField]
		private UIPlayTween _ptLeave;

		private EventDispatcher<PanelDungeonFormationEvent> _evt;

		public EventDispatcher<PanelDungeonFormationEvent> Event
		{
			get
			{
				if (_evt == null)
				{
					_evt = new EventDispatcher<PanelDungeonFormationEvent>();
				}
				return _evt;
			}
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
			UIEventListener.Get(_btnCancel.gameObject).onClick = CancelOnClick;
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		public void OpenDeploymentUI()
		{
			_ptEnter.Play(forward: true);
		}

		public void ClosePanel()
		{
			SingletonBase<PanelManager>.Instance.ClosePanel("panel_dungeon_formation");
		}

		private void CancelOnClick(GameObject go)
		{
			if (_editDeployment.CheckIsChanged())
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(1023, (Action<UnitSettingOption[]>)SendDeploymentCompiledRpc, (Action<UnitSettingOption[]>)ClosePanelDungeonFormation, (UnitSettingOption[])null);
			}
			else
			{
				ClosePanelDungeonFormation(null);
			}
		}

		private void SendDeploymentCompiledRpc(UnitSettingOption[] param)
		{
			Action compiledAction = delegate
			{
				ClosePanelDungeonFormation(null);
			};
			_editDeployment.SendDeploymentCompileRpc(compiledAction);
		}

		private void ClosePanelDungeonFormation(UnitSettingOption[] param)
		{
			_ptLeave.Play(forward: true);
		}
	}
}
